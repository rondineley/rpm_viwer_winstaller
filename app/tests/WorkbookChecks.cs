using System.IO.Compression;
using System.Text;
using RPMViewer.Services;
using UglyToad.PdfPig.Writer;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
public static class WorkbookChecks
{
 public static void Run(string directory,Action<bool,string> check)
 {
  var file=Path.Combine(directory,"Planilha com formatação.xlsx");
  using(var zip=ZipFile.Open(file,ZipArchiveMode.Create))
  {
   void Add(string name,string xml){using var writer=new StreamWriter(zip.CreateEntry(name).Open(),Encoding.UTF8);writer.Write(xml);}
   Add("[Content_Types].xml","""<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/><Override PartName="/xl/sharedStrings.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/><Override PartName="/xl/worksheets/sheet2.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/></Types>""");
   Add("_rels/.rels","""<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>""");
   Add("xl/workbook.xml","""<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="Vendas" sheetId="1" r:id="rId1"/><sheet name="Resumo" sheetId="2" r:id="rId2"/></sheets></workbook>""");
   Add("xl/_rels/workbook.xml.rels","""<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/><Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet2.xml"/><Relationship Id="rId3" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/><Relationship Id="rId4" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings" Target="sharedStrings.xml"/></Relationships>""");
   Add("xl/sharedStrings.xml","""<sst xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><si><r><t>Vendas</t></r><r><t xml:space="preserve"> 2026</t></r></si></sst>""");
   Add("xl/styles.xml","""<styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><fonts count="2"><font><sz val="11"/><name val="Calibri"/></font><font><b/><sz val="14"/><color rgb="FFFFFFFF"/><name val="Arial"/></font></fonts><fills count="3"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill><fill><patternFill patternType="solid"><fgColor rgb="FF107C41"/></patternFill></fill></fills><borders count="2"><border/><border><left style="thin"><color rgb="FF000000"/></left></border></borders><cellXfs count="3"><xf fontId="0" fillId="0" borderId="0" numFmtId="0"/><xf fontId="1" fillId="2" borderId="1" numFmtId="10"><alignment horizontal="center" vertical="center" wrapText="1"/></xf><xf fontId="0" fillId="0" borderId="0" numFmtId="4"/></cellXfs></styleSheet>""");
   Add("xl/worksheets/sheet1.xml","""<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><cols><col min="1" max="1" width="20"/></cols><sheetData><row r="1" ht="30"><c r="A1" t="s" s="1"><v>0</v></c></row><row r="2"><c r="A2" s="1"><v>0.25</v></c><c r="C2" s="2"><f>SUM(A2:B2)</f><v>1250.5</v></c></row></sheetData><mergeCells><mergeCell ref="A1:C1"/></mergeCells></worksheet>""");
   Add("xl/worksheets/sheet2.xml","""<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><sheetData><row r="1"><c r="A1" t="inlineStr"><is><t>Resumo geral</t></is></c></row></sheetData></worksheet>""");
  }
  using(var book=StyledWorkbook.Open(file,CancellationToken.None))
  {
   check(book.Sheets.Count==2&&book.Sheets[0].Name=="Vendas"&&book.Sheets[1].Name=="Resumo","XLSX preserva nomes e ordem das abas");var sheet=book.Sheets[0];
   check(sheet.Cell(0,0).Text=="Vendas 2026"&&book.Sheets[1].Cell(0,0).Text=="Resumo geral","XLSX lê shared strings/rich text e inline strings");
   var style=book.Style(sheet.Cell(0,0).Style);check(style.Font.Name=="Arial"&&style.Font.Bold&&style.Font.Size==14&&style.Font.Color=="#FFFFFF"&&style.Fill=="#107C41","XLSX preserva fonte, negrito, tamanho e cores");
   check(style.Left.Kind=="thin"&&style.Align=="center"&&style.Vertical=="center"&&style.Wrap,"XLSX preserva bordas, alinhamento e quebra de texto");
   check(sheet.RowHeights[0]==40&&sheet.ColumnWidths[0]==145,"XLSX preserva alturas e larguras convertidas para pixels");
   check(sheet.Merges.Single()==new SheetMerge(0,0,0,2),"XLSX preserva intervalo mesclado");
   check(sheet.Cell(1,0).Text=="25,00%"&&sheet.Cell(1,2).Text=="1.250,50","XLSX aplica percentuais e separadores numéricos em pt-BR");
   check(sheet.Cell(1,2).Formula=="=SUM(A2:B2)"&&sheet.Cell(1,2).Text=="1.250,50","Fórmula exibida usa resultado armazenado, sem executar recálculo");
  }
  check(StyledWorkbook.Address("AA100")== (99,26)&&StyledWorkbook.ColumnName(26)=="AA","Endereços da planilha funcionam além da coluna Z");
  using var cancellation=new CancellationTokenSource();cancellation.Cancel();bool canceled=false;try{using var _=StyledWorkbook.Open(file,cancellation.Token);}catch(OperationCanceledException){canceled=true;}check(canceled,"Leitura formatada pode ser cancelada");
  string pdf=Path.Combine(directory,"PDF válido.pdf");var builder=new PdfDocumentBuilder();var page=builder.AddPage(PageSize.A4);var font=builder.AddStandard14Font(Standard14Font.Helvetica);page.AddText("RPM Viewer PDF native text",12,new PdfPoint(25,700),font);File.WriteAllBytes(pdf,builder.Build());
  using var doc=UglyToad.PdfPig.PdfDocument.Open(pdf);check(doc.NumberOfPages==1&&doc.GetPage(1).Text.Contains("RPM Viewer PDF native text"),"Extração de texto PDF funciona sem WebView2");
 }
}
