using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using RPMViewer.Services;
using W=DocumentFormat.OpenXml.Wordprocessing;
using S=DocumentFormat.OpenXml.Spreadsheet;
using P=DocumentFormat.OpenXml.Presentation;
static class SchemaChecks
{
 public static void Run(string root,Action<bool,string> check)
 {
  void Validate(OpenXmlPackage package,string title){var errors=new OpenXmlValidator().Validate(package).ToArray();check(errors.Length==0,title+" · "+string.Join(" | ",errors.Take(3).Select(e=>e.Description)));}
  var word=Path.Combine(root,"schema-word.docx");
  using(var file=WordprocessingDocument.Create(word,WordprocessingDocumentType.Document))
  {var main=file.AddMainDocumentPart();main.Document=new W.Document(new W.Body(new W.Paragraph(new W.Run(new W.Text("Texto inicial"))),new W.SectionProperties()));}
  var doc=LocalOfficeDocument.Open(word);doc.SetText(doc.Pages[0].Paragraphs[0],"Edição com ação\nnova linha");doc.Format(doc.Pages[0].Paragraphs[0],"Arial",14,true,true,true,"center");doc.AddParagraph(doc.Pages[0]);var output=Path.Combine(root,"schema-word-editado.docx");doc.SaveCopy(output);
  using(var file=WordprocessingDocument.Open(output,false))Validate(file,"DOCX editado passa pela validação estrutural do Open XML SDK");
  var xlsx=Path.Combine(root,"schema-excel.xlsx");
  using(var file=SpreadsheetDocument.Create(xlsx,SpreadsheetDocumentType.Workbook))
  {var wb=file.AddWorkbookPart();var ws=wb.AddNewPart<WorksheetPart>();ws.Worksheet=new S.Worksheet(new S.SheetData(new S.Row(new S.Cell{CellReference="A1",CellValue=new S.CellValue("2")},new S.Cell{CellReference="B1",CellFormula=new S.CellFormula("A1+1"),CellValue=new S.CellValue("3")}){RowIndex=1}));wb.Workbook=new S.Workbook(new S.Sheets(new S.Sheet{Name="Dados",SheetId=1,Id=wb.GetIdOfPart(ws)}));}
  var book=LocalOfficeDocument.Open(xlsx);book.SetCell(book.Sheets[0],"A1","12");book.SetCell(book.Sheets[0],"A2","0");book.SetCell(book.Sheets[0],"C2","=SUM(A1:A2)");output=Path.Combine(root,"schema-excel-editado.xlsx");book.SaveCopy(output);
  using(var file=SpreadsheetDocument.Open(output,false))Validate(file,"XLSX editado passa pela validação estrutural do Open XML SDK");
  var pptx=Path.Combine(root,"schema-slides.pptx");
  using(var file=PresentationDocument.Create(pptx,PresentationDocumentType.Presentation))
  {
   var main=file.AddPresentationPart();var slide=main.AddNewPart<SlidePart>();
   var xml=$"<p:sld xmlns:p='{LocalOfficeDocument.P}' xmlns:a='{LocalOfficeDocument.A}'><p:cSld><p:spTree><p:nvGrpSpPr><p:cNvPr id='1' name='Grupo'/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr><p:grpSpPr/><p:sp><p:nvSpPr><p:cNvPr id='2' name='Texto'/><p:cNvSpPr/><p:nvPr/></p:nvSpPr><p:spPr/><p:txBody><a:bodyPr/><a:lstStyle/><a:p><a:r><a:t>Título</a:t></a:r></a:p></p:txBody></p:sp></p:spTree></p:cSld></p:sld>";
   using var input=new MemoryStream(Encoding.UTF8.GetBytes(xml));slide.FeedData(input);
   var master=main.AddNewPart<SlideMasterPart>();var layout=master.AddNewPart<SlideLayoutPart>();slide.AddPart(layout);layout.AddPart(master);
   void Feed(OpenXmlPart part,string content){using var data=new MemoryStream(Encoding.UTF8.GetBytes(content));part.FeedData(data);}
   var group="<p:spTree><p:nvGrpSpPr><p:cNvPr id='1' name='Grupo'/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr><p:grpSpPr/></p:spTree>";
   Feed(master,$"<p:sldMaster xmlns:p='{LocalOfficeDocument.P}' xmlns:a='{LocalOfficeDocument.A}' xmlns:r='{LocalOfficeDocument.R}'><p:cSld>{group}</p:cSld><p:clrMap bg1='lt1' tx1='dk1' bg2='lt2' tx2='dk2' accent1='accent1' accent2='accent2' accent3='accent3' accent4='accent4' accent5='accent5' accent6='accent6' hlink='hlink' folHlink='folHlink'/><p:sldLayoutIdLst><p:sldLayoutId id='2147483649' r:id='{master.GetIdOfPart(layout)}'/></p:sldLayoutIdLst><p:txStyles><p:titleStyle/><p:bodyStyle/><p:otherStyle/></p:txStyles></p:sldMaster>");
   Feed(layout,$"<p:sldLayout xmlns:p='{LocalOfficeDocument.P}' xmlns:a='{LocalOfficeDocument.A}' type='blank'><p:cSld>{group}</p:cSld><p:clrMapOvr><a:masterClrMapping/></p:clrMapOvr></p:sldLayout>");
   var theme=master.AddNewPart<ThemePart>();
   var colors=string.Concat(new[]{"dk1","lt1","dk2","lt2","accent1","accent2","accent3","accent4","accent5","accent6","hlink","folHlink"}.Select((name,i)=>$"<a:{name}><a:srgbClr val='{(i%2==0?"000000":"FFFFFF")}'/></a:{name}>"));
   var fonts="<a:latin typeface='Arial'/><a:ea typeface=''/><a:cs typeface=''/>";var fill="<a:solidFill><a:schemeClr val='phClr'/></a:solidFill>";
   Feed(theme,$"<a:theme xmlns:a='{LocalOfficeDocument.A}' name='RPM'><a:themeElements><a:clrScheme name='RPM'>{colors}</a:clrScheme><a:fontScheme name='RPM'><a:majorFont>{fonts}</a:majorFont><a:minorFont>{fonts}</a:minorFont></a:fontScheme><a:fmtScheme name='RPM'><a:fillStyleLst>{string.Concat(Enumerable.Repeat(fill,3))}</a:fillStyleLst><a:lnStyleLst>{string.Concat(Enumerable.Repeat("<a:ln w='12700'>"+fill+"</a:ln>",3))}</a:lnStyleLst><a:effectStyleLst>{string.Concat(Enumerable.Repeat("<a:effectStyle><a:effectLst/></a:effectStyle>",3))}</a:effectStyleLst><a:bgFillStyleLst>{string.Concat(Enumerable.Repeat(fill,3))}</a:bgFillStyleLst></a:fmtScheme></a:themeElements></a:theme>");
   main.Presentation=new P.Presentation(new P.SlideMasterIdList(new P.SlideMasterId{Id=2147483648,RelationshipId=main.GetIdOfPart(master)}),new P.SlideIdList(new P.SlideId{Id=256,RelationshipId=main.GetIdOfPart(slide)}),new P.SlideSize{Cx=12192000,Cy=6858000},new P.NotesSize{Cx=6858000,Cy=9144000});
  }
  var deck=LocalOfficeDocument.Open(pptx);deck.SetText(deck.Pages[0].Paragraphs[0],"Título editado");deck.Format(deck.Pages[0].Paragraphs[0],"Arial",24,true,false,false,"left");output=Path.Combine(root,"schema-slides-editado.pptx");deck.SaveCopy(output);
  using(var file=PresentationDocument.Open(output,false))Validate(file,"PPTX editado passa pela validação estrutural do Open XML SDK");
 }
}
