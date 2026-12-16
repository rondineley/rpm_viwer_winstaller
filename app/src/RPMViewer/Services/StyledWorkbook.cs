using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using ExcelNumberFormat;
namespace RPMViewer.Services;

public sealed record SheetFont(string Name="Calibri",double Size=11,bool Bold=false,bool Italic=false,string Color="#000000",bool Underline=false,bool Strike=false);
public sealed record SheetBorder(string Kind="none",string Color="#000000");
public sealed record SheetStyle(SheetFont Font,string Fill,SheetBorder Left,SheetBorder Top,SheetBorder Right,SheetBorder Bottom,string Align="general",string Vertical="bottom",bool Wrap=false,int Indent=0,string Format="General");
public sealed record SheetCell(string Text,int Style=0,string? Formula=null,bool Number=false)
{public static readonly SheetCell Empty=new("");}
public sealed record SheetMerge(int Row,int Column,int LastRow,int LastColumn);
public sealed class StyledSheet : IDisposable
{
 public required string Name{get;init;}public int RowCount=200,ColumnCount=26;public double DefaultRowHeight=20,DefaultColumnWidth=64;
 public Dictionary<int,double> RowHeights=new(),ColumnWidths=new();public List<SheetMerge> Merges=new();public double[] RowTops=Array.Empty<double>(),ColumnTops=Array.Empty<double>();
 readonly Dictionary<int,long> offsets=new();readonly Dictionary<int,Dictionary<int,SheetCell>> cache=new();readonly object gate=new();readonly string temporary=Path.Combine(LibraryStore.Root,"sheet-"+Guid.NewGuid().ToString("N")+".rows");FileStream? input;
 public FileStream CreateOutput()=>File.Create(temporary);
 public void Append(int row,Dictionary<int,SheetCell> cells,FileStream output){offsets[row]=output.Position;var bytes=JsonSerializer.SerializeToUtf8Bytes(cells);output.Write(bytes);output.WriteByte(10);}
 public Dictionary<int,SheetCell> Read(int row)
 {
  lock(gate)
  {
   if(cache.TryGetValue(row,out var found))return found;if(!offsets.TryGetValue(row,out var offset))return new();
   input??=new FileStream(temporary,FileMode.Open,FileAccess.Read,FileShare.Read);input.Position=offset;using var reader=new StreamReader(input,Encoding.UTF8,false,4096,true);
   var values=JsonSerializer.Deserialize<Dictionary<int,SheetCell>>(reader.ReadLine()!)??new();if(cache.Count>=256)cache.Clear();cache[row]=values;return values;
  }
 }
 public SheetCell Cell(int row,int column)=>Read(row).GetValueOrDefault(column)??SheetCell.Empty;
 public void Finish()
 {
  RowTops=new double[RowCount+1];for(int i=0;i<RowCount;i++)RowTops[i+1]=RowTops[i]+RowHeights.GetValueOrDefault(i,DefaultRowHeight);
  ColumnTops=new double[ColumnCount+1];for(int i=0;i<ColumnCount;i++)ColumnTops[i+1]=ColumnTops[i]+ColumnWidths.GetValueOrDefault(i,DefaultColumnWidth);
 }
 public void Dispose(){lock(gate){input?.Dispose();input=null;cache.Clear();}try{File.Delete(temporary);}catch(IOException){}catch(UnauthorizedAccessException){}}
}
public sealed class StyledWorkbook : IDisposable
{
 public List<StyledSheet> Sheets=new();public List<SheetStyle> Styles=new();public bool HasUnsupportedFeatures;public static readonly SheetStyle DefaultStyle=new(new(),"#FFFFFF",new(),new(),new(),new());
 static XNamespace s="http://schemas.openxmlformats.org/spreadsheetml/2006/main",r="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
 static int Int(XAttribute? value,int fallback=0)=>int.TryParse(value?.Value,NumberStyles.Integer,CultureInfo.InvariantCulture,out var i)?i:fallback;
 static double Number(XAttribute? value,double fallback)=>double.TryParse(value?.Value,NumberStyles.Float,CultureInfo.InvariantCulture,out var d)?d:fallback;
 static bool Bool(XAttribute? value)=>value?.Value is "1" or "true";
 static XmlReader Reader(ZipArchiveEntry entry)=>XmlReader.Create(entry.Open(),new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,CloseInput=true,MaxCharactersInDocument=1_000_000_000});
 static XDocument? Xml(ZipArchive zip,string name){var e=zip.GetEntry(name);if(e==null)return null;using var reader=Reader(e);return XDocument.Load(reader);}
 static readonly string[] indexed={"000000","FFFFFF","FF0000","00FF00","0000FF","FFFF00","FF00FF","00FFFF","000000","FFFFFF","FF0000","00FF00","0000FF","FFFF00","FF00FF","00FFFF","800000","008000","000080","808000","800080","008080","C0C0C0","808080","9999FF","993366","FFFFCC","CCFFFF","660066","FF8080","0066CC","CCCCFF","000080","FF00FF","FFFF00","00FFFF","800080","800000","008080","0000FF","00CCFF","CCFFFF","CCFFCC","FFFF99","99CCFF","FF99CC","CC99FF","FFCC99","3366FF","33CCCC","99CC00","FFCC00","FF9900","FF6600","666699","969696","003366","339966","003300","333300","993300","993366","333399","333333"};
 public static StyledWorkbook Open(string path,CancellationToken token)
 {
  var book=new StyledWorkbook();try{using var zip=ZipFile.OpenRead(path);var workbook=Xml(zip,"xl/workbook.xml")??throw new InvalidDataException("Estrutura XLSX indisponível.");XNamespace s=workbook.Root!.Name.Namespace;var rels=Xml(zip,"xl/_rels/workbook.xml.rels");
   var targets=rels?.Root?.Elements().Where(x=>x.Attribute("TargetMode")?.Value!="External").ToDictionary(x=>x.Attribute("Id")!.Value,x=>x.Attribute("Target")!.Value)??new();
   book.ReadStyles(zip);var strings=new List<string>();var stringsEntry=zip.GetEntry("xl/sharedStrings.xml");if(stringsEntry!=null){using var reader=Reader(stringsEntry);while(reader.Read()){token.ThrowIfCancellationRequested();if(reader.NodeType==XmlNodeType.Element&&reader.LocalName=="si"){using var sub=reader.ReadSubtree();var element=XElement.Load(sub);strings.Add(string.Concat(element.Descendants(s+"t").Select(x=>x.Value)));}}}
   bool date1904=Bool(workbook.Root?.Element(s+"workbookPr")?.Attribute("date1904"));
   foreach(var item in workbook.Descendants(s+"sheet"))
   {
    token.ThrowIfCancellationRequested();if(item.Attribute("state")?.Value is "hidden" or "veryHidden")continue;string id=item.Attribute(r+"id")?.Value??item.Attributes().FirstOrDefault(a=>a.Name.LocalName=="id")?.Value??"";if(!targets.TryGetValue(id,out var target))continue;
    string entryName=new Uri(new Uri("https://local/xl/workbook.xml"),target).AbsolutePath.TrimStart('/');var entry=zip.GetEntry(entryName);if(entry==null)continue;
    var sheet=new StyledSheet{Name=item.Attribute("name")?.Value??"Planilha"};book.Sheets.Add(sheet);using(var output=sheet.CreateOutput())using(var reader=Reader(entry))
    {
     while(reader.Read())
     {
      token.ThrowIfCancellationRequested();if(reader.NodeType!=XmlNodeType.Element)continue;
      if(reader.LocalName=="sheetFormatPr"){sheet.DefaultRowHeight=Number(reader.GetAttribute("defaultRowHeight") is {} h?new XAttribute("h",h):null,15)*4/3;}
      else if(reader.LocalName=="col")
      {
       int min=int.TryParse(reader.GetAttribute("min"),out var a)?a:1,max=int.TryParse(reader.GetAttribute("max"),out var b)?b:min;bool hidden=reader.GetAttribute("hidden") is "1" or "true";double width=double.TryParse(reader.GetAttribute("width"),NumberStyles.Float,CultureInfo.InvariantCulture,out var w)?Math.Floor(w*7+5):64;
       for(int c=Math.Max(0,min-1);c<Math.Min(16384,max);c++)sheet.ColumnWidths[c]=hidden?0:width;
      }
      else if(reader.LocalName=="row")
      {
       using var sub=reader.ReadSubtree();var row=XElement.Load(sub);int ri=Int(row.Attribute("r"),1)-1;if(ri<0||ri>=1048576)continue;sheet.RowCount=Math.Max(sheet.RowCount,ri+1);if(row.Attribute("ht")!=null)sheet.RowHeights[ri]=Number(row.Attribute("ht"),15)*4/3;if(Bool(row.Attribute("hidden")))sheet.RowHeights[ri]=0;
       var cells=new Dictionary<int,SheetCell>();foreach(var cell in row.Elements(s+"c"))
       {
        var address=Address(cell.Attribute("r")?.Value??"A1");int ci=address.Column;if(ci<0||ci>=16384)continue;int style=Int(cell.Attribute("s"));string type=cell.Attribute("t")?.Value??"n",value=cell.Element(s+"v")?.Value??"";bool numeric=false;
        if(type=="s")value=int.TryParse(value,out var si)&&si>=0&&si<strings.Count?strings[si]:"";else if(type=="inlineStr")value=string.Concat(cell.Descendants(s+"t").Select(x=>x.Value));else if(type=="b")value=value=="1"?"VERDADEIRO":"FALSO";
        else if(type=="n"&&double.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out var n))
        {numeric=true;var format=book.Style(style).Format;try{var parsed=new NumberFormat(format);if(date1904&&parsed.IsDateTimeFormat)n+=1462;value=parsed.Format(n,CultureInfo.GetCultureInfo("pt-BR"));}catch{value=n.ToString(CultureInfo.GetCultureInfo("pt-BR"));}}
        string? formula=cell.Element(s+"f") is {} f?"="+(f.Value.Length>0?f.Value:"[fórmula compartilhada]"):null;
        cells[ci]=new(value,style,formula,numeric);sheet.ColumnCount=Math.Max(sheet.ColumnCount,ci+1);
       }
       sheet.Append(ri,cells,output);
      }
      else if(reader.LocalName=="mergeCell")
      {string[] range=(reader.GetAttribute("ref")??"").Split(':');if(range.Length==2){var first=Address(range[0]);var last=Address(range[1]);sheet.Merges.Add(new(first.Row,first.Column,last.Row,last.Column));sheet.RowCount=Math.Max(sheet.RowCount,last.Row+1);sheet.ColumnCount=Math.Max(sheet.ColumnCount,last.Column+1);}}
      else if(reader.LocalName is "conditionalFormatting" or "drawing" or "extLst")book.HasUnsupportedFeatures=true;
     }
    }
    sheet.Finish();
   }
   if(book.Sheets.Count==0)throw new InvalidDataException("Nenhuma planilha disponível.");return book;
  }catch{book.Dispose();throw;}
 }
 public SheetStyle Style(int index)=>index>=0&&index<Styles.Count?Styles[index]:DefaultStyle;
 public static (int Row,int Column) Address(string address){int column=0,index=0;while(index<address.Length&&char.IsLetter(address[index])){column=column*26+char.ToUpperInvariant(address[index])-64;index++;}return (int.TryParse(address[index..],out var row)?Math.Clamp(row-1,0,1048575):0,Math.Clamp(column-1,0,16383));}
 public static string ColumnName(int column){string result="";for(int n=column+1;n>0;n=(n-1)/26)result=(char)('A'+(n-1)%26)+result;return result;}
 void ReadStyles(ZipArchive zip)
 {
  var theme=Xml(zip,"xl/theme/theme1.xml");XNamespace a=theme?.Root?.Name.Namespace??"http://schemas.openxmlformats.org/drawingml/2006/main";var scheme=theme?.Descendants(a+"clrScheme").FirstOrDefault();string[] names={"lt1","dk1","lt2","dk2","accent1","accent2","accent3","accent4","accent5","accent6","hlink","folHlink"};
  string Color(XElement? element,string fallback)
  {
   if(element==null)return fallback;string? value=element.Attribute("rgb")?.Value;
   if(value==null&&int.TryParse(element.Attribute("theme")?.Value,out var t)&&t>=0&&t<names.Length){var color=scheme?.Element(a+names[t])?.Elements().FirstOrDefault();value=color?.Attribute("lastClr")?.Value??color?.Attribute("val")?.Value;}
   if(value==null&&int.TryParse(element.Attribute("indexed")?.Value,out var i)&&i>=0&&i<indexed.Length)value=indexed[i];
   if(value==null)return fallback;if(value.Length==8)value=value[2..];if(value.Length!=6||!uint.TryParse(value,NumberStyles.HexNumber,CultureInfo.InvariantCulture,out var rgb))return fallback;
   double tint=Number(element.Attribute("tint"),0);byte Adjust(int shift){int c=(int)(rgb>>shift)&255;return (byte)Math.Clamp((int)Math.Round(tint<0?c*(1+tint):c*(1-tint)+255*tint),0,255);}
   return $"#{Adjust(16):X2}{Adjust(8):X2}{Adjust(0):X2}";
  }
  var root=Xml(zip,"xl/styles.xml")?.Root;if(root==null){Styles.Add(DefaultStyle);return;}XNamespace s=root.Name.Namespace;
  var fonts=root.Element(s+"fonts")?.Elements(s+"font").Select(f=>new SheetFont(f.Element(s+"name")?.Attribute("val")?.Value??"Calibri",Number(f.Element(s+"sz")?.Attribute("val"),11),f.Element(s+"b") is {} b&&b.Attribute("val")?.Value!="0",f.Element(s+"i") is {} it&&it.Attribute("val")?.Value!="0",Color(f.Element(s+"color"),"#000000"),f.Element(s+"u")!=null,f.Element(s+"strike")!=null)).ToArray()??new[]{new SheetFont()};
  var fills=root.Element(s+"fills")?.Elements(s+"fill").Select(f=>f.Element(s+"patternFill") is {} pattern&&pattern.Attribute("patternType")?.Value=="solid"?Color(pattern.Element(s+"fgColor"),"#FFFFFF"):"#FFFFFF").ToArray()??new[]{"#FFFFFF"};
  SheetBorder Border(XElement? b)=>new(b?.Attribute("style")?.Value??"none",Color(b?.Element(s+"color"),"#000000"));
  var borders=root.Element(s+"borders")?.Elements(s+"border").Select(b=>new[]{Border(b.Element(s+"left")),Border(b.Element(s+"top")),Border(b.Element(s+"right")),Border(b.Element(s+"bottom"))}).ToArray()??Array.Empty<SheetBorder[]>();
  var formats=new Dictionary<int,string>{{0,"General"},{1,"0"},{2,"0.00"},{3,"#,##0"},{4,"#,##0.00"},{9,"0%"},{10,"0.00%"},{11,"0.00E+00"},{12,"# ?/?"},{13,"# ??/??"},{14,"dd/mm/yyyy"},{15,"d-mmm-yy"},{16,"d-mmm"},{17,"mmm-yy"},{18,"h:mm AM/PM"},{19,"h:mm:ss AM/PM"},{20,"h:mm"},{21,"h:mm:ss"},{22,"dd/mm/yyyy h:mm"},{37,"#,##0 ;(#,##0)"},{38,"#,##0 ;[Red](#,##0)"},{39,"#,##0.00;(#,##0.00)"},{40,"#,##0.00;[Red](#,##0.00)"},{45,"mm:ss"},{46,"[h]:mm:ss"},{47,"mmss.0"},{49,"@"}};
  foreach(var format in root.Element(s+"numFmts")?.Elements(s+"numFmt")??Enumerable.Empty<XElement>())formats[Int(format.Attribute("numFmtId"))]=format.Attribute("formatCode")?.Value??"General";
  foreach(var cell in root.Element(s+"cellXfs")?.Elements(s+"xf")??Enumerable.Empty<XElement>())
  {int fi=Int(cell.Attribute("fontId")),fill=Int(cell.Attribute("fillId")),bi=Int(cell.Attribute("borderId"));var border=bi<borders.Length?borders[bi]:new[]{new SheetBorder(),new SheetBorder(),new SheetBorder(),new SheetBorder()};var align=cell.Element(s+"alignment");Styles.Add(new(fi<fonts.Length?fonts[fi]:new(),fill<fills.Length?fills[fill]:"#FFFFFF",border[0],border[1],border[2],border[3],align?.Attribute("horizontal")?.Value??"general",align?.Attribute("vertical")?.Value??"bottom",Bool(align?.Attribute("wrapText")),Int(align?.Attribute("indent")),formats.GetValueOrDefault(Int(cell.Attribute("numFmtId")),"General")));}
  if(Styles.Count==0)Styles.Add(DefaultStyle);
 }
 public void Dispose(){foreach(var sheet in Sheets)sheet.Dispose();}
}
