using System.Xml.Linq;
using RPMViewer.Services;
static class SlideLayoutChecks
{
 public static void Run(Action<bool,string> check)
 {
  var a=LocalOfficeDocument.A;var p=LocalOfficeDocument.P;
  XElement Shape(double x=0,double y=0,double w=914400,double h=457200)=>new(p+"sp",new XElement(p+"spPr",new XElement(a+"xfrm",new XElement(a+"off",new XAttribute("x",x),new XAttribute("y",y)),new XElement(a+"ext",new XAttribute("cx",w),new XAttribute("cy",h)))),new XElement(p+"txBody",new XElement(a+"bodyPr"),new XElement(a+"lstStyle"),new XElement(a+"p",new XElement(a+"r",new XElement(a+"rPr",new XAttribute("sz",7200)),new XElement(a+"t","Título")))));
  bool Near(double x,double y)=>Math.Abs(x-y)<.00001;
  double wide=960d/12192000;var shape=Shape(-914400,457200);string original=shape.ToString();var box=OfficeSlideLayout.Read(shape,wide);
  check(Near(box.FontUnit*72,72),"Fonte 72 pt em slide 16:9 de 13,33 pol. usa 72 unidades, sem acréscimo de 33%");
  check(Near(box.X,-72)&&Near(box.Y,36),"Preserva deslocamento negativo e posição original sem prender à borda");
  check(Near(box.Width,72)&&Near(box.Height,36),"Largura e altura são convertidas pela mesma escala do slide");
  check(Near(OfficeSlideLayout.Read(shape,960d/9144000).FontUnit*72,96),"Slide físico de 10 pol. tem escala de fonte diferente do slide de 13,33 pol.");
  shape.Element(p+"txBody")!.Element(a+"bodyPr")!.Add(new XElement(a+"normAutofit",new XAttribute("fontScale",80000)));
  check(Near(OfficeSlideLayout.Read(shape,wide).FontUnit*72,57.6),"Aplica fontScale 80000 do ajuste de texto");
  shape.Descendants(a+"normAutofit").Single().SetAttributeValue("fontScale","80%");check(Near(OfficeSlideLayout.Read(shape,wide).FontUnit*72,57.6),"Também interpreta escala percentual de ajuste automático");
  shape.Element(p+"txBody")!.Element(a+"bodyPr")!.SetAttributeValue("anchor","ctr");check(OfficeSlideLayout.Read(shape,wide).Anchor=="ctr","Mantém ancoragem vertical central do texto");
  shape.Element(p+"spPr")!.Element(a+"xfrm")!.SetAttributeValue("rot",5400000);check(Near(OfficeSlideLayout.Read(shape,wide).Rotation,90),"Rotação de 5.400.000 unidades equivale a 90 graus");
  var child=Shape(457200,228600,457200,228600);var group=new XElement(p+"grpSp",new XElement(p+"grpSpPr",new XElement(a+"xfrm",new XElement(a+"off",new XAttribute("x",914400),new XAttribute("y",457200)),new XElement(a+"ext",new XAttribute("cx",1828800),new XAttribute("cy",914400)),new XElement(a+"chOff",new XAttribute("x",0),new XAttribute("y",0)),new XElement(a+"chExt",new XAttribute("cx",914400),new XAttribute("cy",914400)))),child);
  var grouped=OfficeSlideLayout.Read(child,1d/9525);check(Near(grouped.X,192)&&Near(grouped.Y,72),"Forma agrupada herda translação e escala do grupo");check(Near(grouped.Width,96)&&Near(grouped.Height,24),"Extensões de grupo são aplicadas aos dois eixos");
  var pic=new XElement(p+"pic",new XElement(p+"spPr",new XElement(a+"xfrm",new XElement(a+"ext",new XAttribute("cx",914400),new XAttribute("cy",914400)))),new XElement(p+"blipFill",new XElement(a+"srcRect",new XAttribute("l",10000),new XAttribute("t",20000),new XAttribute("r",5000))));var crop=OfficeSlideLayout.Read(pic,wide).Crop;check(Near(crop.Left,.1)&&Near(crop.Top,.2)&&Near(crop.Right,.05),"Recorte da imagem respeita srcRect");
  var fallback=Shape(914400,0,1828800,914400);fallback.AddFirst(new XElement(p+"nvSpPr",new XElement(p+"nvPr",new XElement(p+"ph",new XAttribute("idx",2)))));var placeholder=new XElement(p+"sp",new XElement(p+"nvSpPr",new XElement(p+"nvPr",new XElement(p+"ph",new XAttribute("idx",2)))));var layout=new XElement(p+"sldLayout",new XElement(p+"cSld",new XElement(p+"spTree",fallback)));check(OfficeSlideLayout.Placeholder(placeholder,layout)==fallback,"Placeholder encontra a geometria no layout pelo índice");check(Near(OfficeSlideLayout.Read(placeholder,wide,fallback).Width,144),"Usa largura herdada quando o slide não contém xfrm direto");
  foreach(var size in new[]{(Width:1200d,Height:672d),(Width:260d,Height:800d),(Width:2000d,Height:320d)}){double scale=OfficeSlideLayout.Fit(size.Width,size.Height,960,540);check(960*scale<=size.Width+.001&&540*scale<=size.Height+.001,"Ajustar mantém todo o slide visível em viewport "+size.Width+"×"+size.Height);}
  var untouched=Shape();var before=untouched.ToString();OfficeSlideLayout.Read(untouched,wide);check(untouched.ToString()==before,"Cálculo visual não altera coordenadas, fonte ou XML do original");
 }
}
