using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;
namespace RPMViewer.Services;

public sealed class LocalOfficeParagraph
{
 public required XElement Element;public required string Part;public required XNamespace Ns;public bool Word;
 public IEnumerable<XElement> TextNodes=>Element.Descendants().Where(x=>x.Name==Ns+"t"&&x.Ancestors(Ns+"p").FirstOrDefault()==Element);
 public string Text=>string.Concat(Element.Descendants().Where(x=>(x.Name==Ns+"t"||x.Name==Ns+"br"||x.Name==Ns+"tab")&&x.Ancestors(Ns+"p").FirstOrDefault()==Element).Select(x=>x.Name.LocalName=="br"?"\n":x.Name.LocalName=="tab"?"\t":x.Value));
 public double Size=12;public string Font="Arial",Align="left";public bool Bold,Italic,Underline;
 public bool Locked=>Element.Descendants().Any(x=>x.Name.LocalName is "fldChar" or "fldSimple" or "ins" or "del" or "fld" or "rPrChange");
}
public sealed class LocalOfficePage
{
 public required string Name,Part;public required XElement Root;public List<LocalOfficeParagraph> Paragraphs=new();
 public double Width=960,Height=540,EmuScale=1d/9525;public XElement? LayoutRoot,MasterRoot,ThemeRoot;
}
public sealed class LocalOfficeSheet
{
 public required string Name,Part;public required XDocument Xml;public int Rows=100,Columns=26;
 public Dictionary<string,string> Cells=new(StringComparer.OrdinalIgnoreCase);
}
/// <summary>Bounded, offline XML patch editor. Original package parts are retained; no scripts or macros run.</summary>
public sealed class LocalOfficeDocument
{
 public static readonly XNamespace W="http://schemas.openxmlformats.org/wordprocessingml/2006/main",A="http://schemas.openxmlformats.org/drawingml/2006/main",P="http://schemas.openxmlformats.org/presentationml/2006/main",S="http://schemas.openxmlformats.org/spreadsheetml/2006/main",R="http://schemas.openxmlformats.org/officeDocument/2006/relationships";
 readonly byte[] snapshot;readonly Dictionary<string,XDocument> parts=new(StringComparer.Ordinal);
 public string Source{get;}public string Family{get;}public bool Dirty{get;private set;}public bool ReadOnly{get;private set;}
 public string Limitations=>"Editor básico offline · layout aproximado · cópia preserva o original · fórmulas sem recálculo";
 public List<LocalOfficePage> Pages=new();public List<LocalOfficeSheet> Sheets=new();
 public static bool Supports(string path)=>new[]{".docx",".xlsx",".pptx"}.Contains(Path.GetExtension(path),StringComparer.OrdinalIgnoreCase);
 LocalOfficeDocument(string path,byte[] data){Source=path;snapshot=data;Family=Path.GetExtension(path).ToLowerInvariant();}
 public static LocalOfficeDocument Open(string path,CancellationToken token=default)
 {
  if(!Supports(path))throw new NotSupportedException("O editor independente desta versão edita DOCX, XLSX e PPTX. DOC, XLS, PPT, OpenDocument e arquivos com macros ainda não têm edição neste mecanismo. Não é necessário instalar LibreOffice; esses formatos exigem implementação adicional.");
  if(new FileInfo(path).Length>96*1024*1024)throw new IOException("Documento acima do limite de edição local de 96 MB.");
  token.ThrowIfCancellationRequested();byte[] snapshot;
  using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,131072,FileOptions.SequentialScan))
  {
   if(file.Length>96*1024*1024)throw new IOException("Documento acima do limite de edição local de 96 MB.");snapshot=new byte[checked((int)file.Length)];int offset=0;
   while(offset<snapshot.Length){token.ThrowIfCancellationRequested();int read=file.Read(snapshot,offset,Math.Min(131072,snapshot.Length-offset));if(read==0)throw new IOException("O documento mudou durante a leitura.");offset+=read;}
  }
  var model=new LocalOfficeDocument(path,snapshot);
  using var zip=new ZipArchive(new MemoryStream(model.snapshot),ZipArchiveMode.Read);long total=0;
  if(zip.Entries.Count>15000)throw new InvalidDataException("Pacote com entradas demais.");
  if(zip.Entries.Select(e=>e.FullName).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=zip.Entries.Count)throw new InvalidDataException("Pacote com nomes de partes duplicados.");
  foreach(var entry in zip.Entries){token.ThrowIfCancellationRequested();total=checked(total+entry.Length);if(total>256*1024*1024)throw new InvalidDataException("Pacote expandido excede 256 MB.");if(entry.FullName.StartsWith("_xmlsignatures/",StringComparison.OrdinalIgnoreCase)||entry.FullName.EndsWith("vbaProject.bin",StringComparison.OrdinalIgnoreCase))model.ReadOnly=true;}
  if(model.Family==".docx")model.LoadWord();else if(model.Family==".pptx")model.LoadSlides();else model.LoadSheets();
  token.ThrowIfCancellationRequested();return model;
 }
 XDocument Xml(string part)
 {
  if(parts.TryGetValue(part,out var found))return found;
  using var zip=new ZipArchive(new MemoryStream(snapshot),ZipArchiveMode.Read);var entry=zip.GetEntry(part)??throw new InvalidDataException("Parte ausente: "+part);
  if(entry.Length>16*1024*1024)throw new InvalidDataException("Parte XML acima do limite de 16 MB.");
  using(var depth=XmlReader.Create(entry.Open(),new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=16*1024*1024,CloseInput=true}))while(depth.Read())if(depth.Depth>128)throw new InvalidDataException("Estrutura XML profunda demais para o editor.");
  using var reader=XmlReader.Create(entry.Open(),new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=16*1024*1024,CloseInput=true});
  var xml=XDocument.Load(reader,LoadOptions.PreserveWhitespace);parts[part]=xml;return xml;
 }
 public byte[]? Resource(string from,string id)
 {
  var target=Target(from,id);if(target==null)return null;
  using var zip=new ZipArchive(new MemoryStream(snapshot),ZipArchiveMode.Read);var e=zip.GetEntry(target);if(e==null||e.Length>12*1024*1024)return null;using var input=e.Open();using var output=new MemoryStream();input.CopyTo(output);return output.ToArray();
 }
 string? Target(string from,string id)
 {
  string rel=Path.GetDirectoryName(from)!.Replace('\\','/')+"/_rels/"+Path.GetFileName(from)+".rels";
  XDocument xml;try{xml=Xml(rel);}catch(InvalidDataException){return null;}
  var item=xml.Root?.Elements().FirstOrDefault(x=>x.Attribute("Id")?.Value==id&&x.Attribute("TargetMode")?.Value!="External");if(item==null)return null;
  var target=item.Attribute("Target")?.Value;if(target==null||target.Contains('\\')||target.Contains(':'))return null;
  var uri=new Uri(new Uri("https://package.local/"+from),target);return uri.Host=="package.local"?Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')):null;
 }
 LocalOfficePage Page(string name,string part,XElement root,bool word)
 {
  var page=new LocalOfficePage{Name=name,Part=part,Root=root};var ns=word?W:A;
  foreach(var p in root.DescendantsAndSelf(ns+"p"))
  {
   if(page.Paragraphs.Count>5000)throw new InvalidDataException("Documento excede 5.000 parágrafos por seção.");
   var properties=word?p.Descendants(W+"rPr").FirstOrDefault():p.Descendants(A+"rPr").FirstOrDefault();
   var text=new LocalOfficeParagraph{Element=p,Part=part,Ns=ns,Word=word};
   if(word){text.Bold=properties?.Element(W+"b") is {} b&&b.Attribute(W+"val")?.Value is not ("0" or "false" or "off");text.Italic=properties?.Element(W+"i") is {} italic&&italic.Attribute(W+"val")?.Value is not ("0" or "false" or "off");text.Underline=properties?.Element(W+"u") is {} under&&under.Attribute(W+"val")?.Value!="none";text.Font=properties?.Element(W+"rFonts")?.Attribute(W+"ascii")?.Value??"Arial";text.Size=double.TryParse(properties?.Element(W+"sz")?.Attribute(W+"val")?.Value,out var size)&&double.IsFinite(size)?Math.Clamp(size/2,6,96):12;text.Align=p.Element(W+"pPr")?.Element(W+"jc")?.Attribute(W+"val")?.Value??"left";}
   else{text.Font=properties?.Element(A+"latin")?.Attribute("typeface")?.Value??"Arial";text.Underline=properties?.Attribute("u")?.Value is not (null or "none");text.Bold=properties?.Attribute("b")?.Value=="1";text.Italic=properties?.Attribute("i")?.Value=="1";text.Size=double.TryParse(properties?.Attribute("sz")?.Value,out var size)&&double.IsFinite(size)?Math.Clamp(size/100,6,96):20;}
   if(text.Font.Length>128||text.Font.StartsWith('+')||text.Font.IndexOfAny(new[]{':','/','\\','#'})>=0)text.Font="Arial";
   page.Paragraphs.Add(text);
  }
  Pages.Add(page);return page;
 }
 void LoadWord()
 {
  var xml=Xml("word/document.xml");var body=xml.Root?.Element(W+"body")??throw new InvalidDataException("Conteúdo Word indisponível.");Page("Documento","word/document.xml",body,true);
  using var zip=new ZipArchive(new MemoryStream(snapshot),ZipArchiveMode.Read);
  foreach(var e in zip.Entries.Where(x=>x.FullName.StartsWith("word/header")&&x.FullName.EndsWith(".xml")||x.FullName.StartsWith("word/footer")&&x.FullName.EndsWith(".xml")))Page(Path.GetFileNameWithoutExtension(e.FullName).Replace("header","Cabeçalho ").Replace("footer","Rodapé "),e.FullName,Xml(e.FullName).Root!,true);
  var settings=zip.GetEntry("word/settings.xml");if(settings!=null&&Xml(settings.FullName).Descendants(W+"documentProtection").Any(x=>x.Attribute(W+"enforcement")?.Value is not ("0" or "false" or "off")))ReadOnly=true;
 }
 (string Part,XElement Root)? Related(string part,string kind)
 {
  string rel=Path.GetDirectoryName(part)!.Replace('\\','/')+"/_rels/"+Path.GetFileName(part)+".rels";
  XDocument xml;try{xml=Xml(rel);}catch(InvalidDataException){return null;}
  var item=xml.Root?.Elements().FirstOrDefault(x=>(x.Attribute("Type")?.Value??"").EndsWith("/"+kind,StringComparison.Ordinal)&&x.Attribute("TargetMode")?.Value!="External");
  if(item==null)return null;var target=Target(part,item.Attribute("Id")?.Value??"");if(target==null)return null;return(target,Xml(target).Root!);
 }
 void LoadSlides()
 {
  var presentation=Xml("ppt/presentation.xml");var size=presentation.Root?.Element(P+"sldSz");
  foreach(var slide in presentation.Descendants(P+"sldId"))
  {
   var target=Target("ppt/presentation.xml",slide.Attribute(R+"id")?.Value??"")??throw new InvalidDataException("Relação de slide inválida.");var page=Page("Slide "+(Pages.Count+1),target,Xml(target).Root!,false);
   if(double.TryParse(size?.Attribute("cx")?.Value,out var w)&&double.TryParse(size?.Attribute("cy")?.Value,out var h)&&w>0&&h>0&&double.IsFinite(w)&&double.IsFinite(h)){page.Width=960;page.EmuScale=960/w;page.Height=Math.Clamp(960*h/w,180,1440);}
   var layout=Related(target,"slideLayout");if(layout is {} l){page.LayoutRoot=l.Root;var master=Related(l.Part,"slideMaster");if(master is {} m){page.MasterRoot=m.Root;var theme=Related(m.Part,"theme");if(theme is {} t)page.ThemeRoot=t.Root;}}
  }
 }
 void LoadSheets()
 {
  var book=Xml("xl/workbook.xml");List<string> strings=new();using(var zip=new ZipArchive(new MemoryStream(snapshot),ZipArchiveMode.Read)){if(zip.GetEntry("xl/sharedStrings.xml")!=null)strings=Xml("xl/sharedStrings.xml").Descendants(S+"si").Select(x=>string.Concat(x.Descendants(S+"t").Select(t=>t.Value))).ToList();}
  foreach(var sh in book.Descendants(S+"sheet"))
  {
   
   var target=Target("xl/workbook.xml",sh.Attribute(R+"id")?.Value??"")??throw new InvalidDataException("Relação de planilha inválida.");var xml=Xml(target);if(xml.Descendants(S+"sheetProtection").Any())ReadOnly=true;
   var sheet=new LocalOfficeSheet{Name=sh.Attribute("name")?.Value??"Planilha",Part=target,Xml=xml};
   foreach(var cell in xml.Descendants(S+"c"))
   {
    if(sheet.Cells.Count>200000)throw new InvalidDataException("Planilha excede 200.000 células preenchidas para edição.");
    var address=cell.Attribute("r")?.Value??"";if(!Address(address,out int row,out int col))continue;sheet.Rows=Math.Max(sheet.Rows,row);sheet.Columns=Math.Max(sheet.Columns,col);
    var value=cell.Element(S+"v")?.Value??"";var formula=cell.Element(S+"f");var type=cell.Attribute("t")?.Value;
    sheet.Cells[address]=formula!=null?"="+formula.Value:type=="inlineStr"?string.Concat(cell.Descendants(S+"t").Select(t=>t.Value)):type=="s"&&int.TryParse(value,out var i)&&i>=0&&i<strings.Count?strings[i]:value;
   }
   if(xml.Descendants(S+"f").Any(x=>x.Attribute("t")?.Value is "shared" or "array"||x.Value==""))ReadOnly=true;
   if(sh.Attribute("state")?.Value is not ("hidden" or "veryHidden"))Sheets.Add(sheet);
  }
 }
 void Editable(){if(ReadOnly)throw new IOException("Documento protegido, assinado ou com macros: edição bloqueada nesta versão.");}
 public void SetText(LocalOfficeParagraph p,string text)
 {
  Editable();if(p.Locked)throw new IOException("Parágrafo com campos ou alterações controladas: edição bloqueada para preservar sua estrutura.");if(text==p.Text)return;if(text.Length>32767)throw new IOException("Texto acima do limite por parágrafo.");
  var nodes=p.TextNodes.ToArray();foreach(var node in nodes.Skip(1))node.Value="";
  if(nodes.Length==0){var run=new XElement(p.Ns+"r",new XElement(p.Ns+"t",new XAttribute(XNamespace.Xml+"space","preserve"),text));var end=p.Element.Element(p.Ns+"endParaRPr");if(end!=null)end.AddBeforeSelf(run);else p.Element.Add(run);}
  else if(p.Word){p.Element.Descendants().Where(x=>(x.Name==W+"br"||x.Name==W+"tab")&&x.Ancestors(W+"p").FirstOrDefault()==p.Element).Remove();var fragments=text.Replace("\r","").Split('\n');var replacement=new List<XElement>();foreach(var line in fragments){if(replacement.Count>0)replacement.Add(new XElement(W+"br"));var tabs=line.Split('\t');for(int i=0;i<tabs.Length;i++){if(i>0)replacement.Add(new XElement(W+"tab"));replacement.Add(new XElement(W+"t",new XAttribute(XNamespace.Xml+"space","preserve"),tabs[i]));}}nodes[0].ReplaceWith(replacement);}
  else nodes[0].Value=text.Replace("\r","").Replace('\n',' ');
  Dirty=true;
 }
 public void Format(LocalOfficeParagraph p,string font,double size,bool bold,bool italic,bool underline,string align)
 {
  Editable();if(p.Locked)throw new IOException("Este parágrafo contém campos protegidos.");if(!double.IsFinite(size)||string.IsNullOrWhiteSpace(font)||font.Length>128)throw new IOException("Fonte ou tamanho inválido.");p.Font=font;p.Size=Math.Clamp(size,6,96);p.Bold=bold;p.Italic=italic;p.Underline=underline;p.Align=align;
  var runs=p.Element.Elements(p.Ns+"r").ToArray();foreach(var run in runs){var pr=run.Element(p.Ns+"rPr");if(pr==null){pr=new XElement(p.Ns+"rPr");run.AddFirst(pr);}if(p.Word){void Value(string name,string value){var e=pr.Element(W+name);if(e==null){e=new XElement(W+name);InsertWordProperty(pr,e);}e.SetAttributeValue(W+"val",value);}Value("b",bold?"1":"0");Value("i",italic?"1":"0");Value("u",underline?"single":"none");Value("sz",Math.Round(p.Size*2).ToString(CultureInfo.InvariantCulture));var fonts=pr.Element(W+"rFonts");if(fonts==null){fonts=new XElement(W+"rFonts");InsertWordProperty(pr,fonts);}fonts.SetAttributeValue(W+"ascii",font);fonts.SetAttributeValue(W+"hAnsi",font);}else{pr.SetAttributeValue("b",bold?"1":"0");pr.SetAttributeValue("i",italic?"1":"0");pr.SetAttributeValue("u",underline?"sng":"none");pr.SetAttributeValue("sz",Math.Round(p.Size*100));var latin=pr.Element(A+"latin");if(latin==null){latin=new XElement(A+"latin");var after=pr.Elements().FirstOrDefault(x=>new[]{"ea","cs","sym","hlinkClick","hlinkMouseOver","rtl","extLst"}.Contains(x.Name.LocalName));if(after==null)pr.Add(latin);else after.AddBeforeSelf(latin);}latin.SetAttributeValue("typeface",font);}}
  if(p.Word){var pr=p.Element.Element(W+"pPr");if(pr==null){pr=new XElement(W+"pPr");p.Element.AddFirst(pr);}var jc=pr.Element(W+"jc");if(jc==null){jc=new XElement(W+"jc");var after=pr.Elements().FirstOrDefault(x=>new[]{"textDirection","textAlignment","textboxTightWrap","outlineLvl","divId","cnfStyle","rPr","sectPr","pPrChange"}.Contains(x.Name.LocalName));if(after==null)pr.Add(jc);else after.AddBeforeSelf(jc);}jc.SetAttributeValue(W+"val",align);}if(!p.Word){var pr=p.Element.Element(A+"pPr");if(pr==null){pr=new XElement(A+"pPr");p.Element.AddFirst(pr);}pr.SetAttributeValue("algn",align=="center"?"ctr":align=="right"?"r":align=="both"?"just":"l");}Dirty=true;
 }
 static void InsertWordProperty(XElement parent,XElement element)
 {
  var order=new[]{"rStyle","rFonts","b","bCs","i","iCs","caps","smallCaps","strike","dstrike","outline","shadow","emboss","imprint","noProof","snapToGrid","vanish","webHidden","color","spacing","w","kern","position","sz","szCs","highlight","u","effect","bdr","shd","fitText","vertAlign","rtl","cs","em","lang","eastAsianLayout","specVanish","oMath","rPrChange"};
  int position=Array.IndexOf(order,element.Name.LocalName);var after=parent.Elements().FirstOrDefault(x=>x.Name.Namespace==W&&Array.IndexOf(order,x.Name.LocalName)>position);if(after==null)parent.Add(element);else after.AddBeforeSelf(element);
 }
 public LocalOfficeParagraph AddParagraph(LocalOfficePage page)
 {
  Editable();if(Family!=".docx")throw new NotSupportedException("Novos parágrafos são suportados no documento Word.");var element=new XElement(W+"p",new XElement(W+"r",new XElement(W+"t","")));var end=page.Root.Element(W+"sectPr");if(end==null)page.Root.Add(element);else end.AddBeforeSelf(element);var p=new LocalOfficeParagraph{Element=element,Part=page.Part,Ns=W,Word=true};page.Paragraphs.Add(p);Dirty=true;return p;
 }
 public static string Column(int number){var s="";while(number>0){number--;s=(char)('A'+number%26)+s;number/=26;}return s;}
 public static bool Address(string text,out int row,out int column){row=0;column=0;int i=0;while(i<text.Length&&char.IsAsciiLetter(text[i])){column=checked(column*26+char.ToUpperInvariant(text[i])-64);i++;if(column>16384)return false;}return column>0&&int.TryParse(text[i..],out row)&&row>0&&row<=1048576;}
 public void SetCell(LocalOfficeSheet sheet,string address,string input)
 {
  Editable();if(!Address(address,out int row,out int column))throw new IOException("Endereço de célula inválido.");if(input=="=")throw new IOException("Informe a fórmula após =.");if(input.Length>32767)throw new IOException("Célula acima de 32.767 caracteres.");
  foreach(var merged in sheet.Xml.Descendants(S+"mergeCell")){var range=(merged.Attribute("ref")?.Value??"").Split(':');if(range.Length==2&&Address(range[0],out var r1,out var c1)&&Address(range[1],out var r2,out var c2)&&row>=r1&&row<=r2&&column>=c1&&column<=c2&&(row!=r1||column!=c1))throw new IOException("Edite a célula superior esquerda do intervalo mesclado.");}
  var data=sheet.Xml.Root?.Element(S+"sheetData")??throw new InvalidDataException("sheetData ausente.");var re=data.Elements(S+"row").FirstOrDefault(x=>x.Attribute("r")?.Value==row.ToString());if(re==null){re=new XElement(S+"row",new XAttribute("r",row));var after=data.Elements(S+"row").FirstOrDefault(x=>int.TryParse(x.Attribute("r")?.Value,out var rr)&&rr>row);if(after==null)data.Add(re);else after.AddBeforeSelf(re);}
  var cell=re.Elements(S+"c").FirstOrDefault(x=>x.Attribute("r")?.Value==address);if(cell==null){cell=new XElement(S+"c",new XAttribute("r",address));var after=re.Elements(S+"c").FirstOrDefault(x=>Address(x.Attribute("r")?.Value??"",out _,out var c)&&c>column);if(after==null)re.Add(cell);else after.AddBeforeSelf(cell);}
  void AddCell(XElement content){var ext=cell.Element(S+"extLst");if(ext==null)cell.Add(content);else ext.AddBeforeSelf(content);}
  cell.Elements().Where(x=>x.Name==S+"f"||x.Name==S+"v"||x.Name==S+"is").Remove();cell.Attribute("t")?.Remove();
  if(input.StartsWith('=')){if(input.Length==1)throw new IOException("Informe a fórmula após =.");AddCell(new XElement(S+"f",input[1..]));}
  else if(double.TryParse(input,NumberStyles.Float,CultureInfo.InvariantCulture,out var number)&&double.IsFinite(number)&&!(input.Length>1&&input[0]=='0'&&char.IsAsciiDigit(input[1]))&&!string.IsNullOrWhiteSpace(input)){AddCell(new XElement(S+"v",input));}
  else{cell.SetAttributeValue("t","inlineStr");AddCell(new XElement(S+"is",new XElement(S+"t",new XAttribute(XNamespace.Xml+"space","preserve"),input)));}
  sheet.Cells[address]=input;sheet.Rows=Math.Max(sheet.Rows,row);sheet.Columns=Math.Max(sheet.Columns,column);Dirty=true;
 }
 public void SaveCopy(string output,CancellationToken token=default)
 {
  Editable();if(!Path.GetExtension(output).Equals(Family,StringComparison.OrdinalIgnoreCase))throw new IOException("A cópia deve manter o formato "+Family+".");if(File.Exists(output)||Path.GetFullPath(output).Equals(Path.GetFullPath(Source),StringComparison.OrdinalIgnoreCase))throw new IOException("Escolha um nome novo. O editor não sobrescreve o original nem cópias existentes.");
  if(Family==".xlsx"&&Dirty){foreach(var xml in parts.Where(p=>p.Key.StartsWith("xl/worksheets/")).Select(p=>p.Value))foreach(var c in xml.Descendants(S+"c").Where(x=>x.Element(S+"f")!=null))c.Element(S+"v")?.Remove();var book=Xml("xl/workbook.xml");var calc=book.Root?.Element(S+"calcPr");if(calc==null){calc=new XElement(S+"calcPr");var after=book.Root!.Elements().FirstOrDefault(x=>new[]{"oleSize","customWorkbookViews","pivotCaches","smartTagPr","smartTagTypes","webPublishing","fileRecoveryPr","webPublishObjects","extLst"}.Contains(x.Name.LocalName));if(after==null)book.Root.Add(calc);else after.AddBeforeSelf(calc);}calc.SetAttributeValue("calcMode","auto");calc.SetAttributeValue("fullCalcOnLoad","1");calc.SetAttributeValue("forceFullCalc","1");}
  token.ThrowIfCancellationRequested();var temporary=output+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{File.WriteAllBytes(temporary,snapshot);using(var zip=ZipFile.Open(temporary,ZipArchiveMode.Update)){foreach(var (name,xml) in parts){token.ThrowIfCancellationRequested();zip.GetEntry(name)?.Delete();using var stream=zip.CreateEntry(name,CompressionLevel.Fastest).Open();xml.Save(stream,SaveOptions.DisableFormatting);}}token.ThrowIfCancellationRequested();File.Move(temporary,output,false);Dirty=false;}finally{if(File.Exists(temporary))File.Delete(temporary);}
 }
}
