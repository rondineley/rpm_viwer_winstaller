using System.Globalization;
using System.Xml.Linq;
namespace RPMViewer.Services;
public readonly record struct SlideCrop(double Left,double Top,double Right,double Bottom);
public readonly record struct SlideBox(double X,double Y,double Width,double Height,double Rotation,bool FlipY,double FontUnit,double LeftInset,double TopInset,double RightInset,double BottomInset,string Anchor,bool AutoFit,SlideCrop Crop);
/// <summary>Display-only DrawingML geometry. Never changes document XML or stored font sizes.</summary>
public static class OfficeSlideLayout
{
 static XNamespace A=LocalOfficeDocument.A,P=LocalOfficeDocument.P;
 readonly record struct Matrix(double A,double B,double C,double D,double X,double Y)
 {
  public (double X,double Y) Point(double x,double y)=>(A*x+C*y+X,B*x+D*y+Y);
  public static Matrix operator *(Matrix l,Matrix r)=>new(l.A*r.A+l.C*r.B,l.B*r.A+l.D*r.B,l.A*r.C+l.C*r.D,l.B*r.C+l.D*r.D,l.A*r.X+l.C*r.Y+l.X,l.B*r.X+l.D*r.Y+l.Y);
 }
 static Matrix T(double x,double y)=>new(1,0,0,1,x,y);
 static Matrix Scale(double x,double y)=>new(x,0,0,y,0,0);
 static Matrix Rotate(double angle){double rad=angle*Math.PI/180;return new(Math.Cos(rad),Math.Sin(rad),-Math.Sin(rad),Math.Cos(rad),0,0);}
 public static double Number(XAttribute? a,double fallback=0)=>double.TryParse(a?.Value,NumberStyles.Float,CultureInfo.InvariantCulture,out var value)&&double.IsFinite(value)?value:fallback;
 static double Percent(XAttribute? a,double fallback){if(a==null)return fallback;var text=a.Value;if(text.EndsWith('%'))return double.TryParse(text[..^1],NumberStyles.Float,CultureInfo.InvariantCulture,out var n)&&double.IsFinite(n)?n/100:fallback;return Number(a,fallback*100000)/100000;}
 static XElement? Transform(XElement shape)=>shape.Element(P+"spPr")?.Element(A+"xfrm");
 public static SlideBox Read(XElement shape,double emuScale,XElement? fallback=null)
 {
  if(!double.IsFinite(emuScale)||emuScale<=0)throw new ArgumentException("Escala de slide inválida.");
  var matrix=Scale(emuScale,emuScale);
  foreach(var group in shape.Ancestors(P+"grpSp").Reverse())
  {
   var g=group.Element(P+"grpSpPr")?.Element(A+"xfrm");if(g==null)continue;
   double x=Number(g.Element(A+"off")?.Attribute("x")),y=Number(g.Element(A+"off")?.Attribute("y")),w=Number(g.Element(A+"ext")?.Attribute("cx"),1),h=Number(g.Element(A+"ext")?.Attribute("cy"),1),cx=Number(g.Element(A+"chOff")?.Attribute("x")),cy=Number(g.Element(A+"chOff")?.Attribute("y")),cw=Number(g.Element(A+"chExt")?.Attribute("cx"),w),ch=Number(g.Element(A+"chExt")?.Attribute("cy"),h);
   if(cw<=0||ch<=0||w<=0||h<=0)continue;
   matrix=matrix*T(x+w/2,y+h/2)*Rotate(Number(g.Attribute("rot"))/60000)*Scale(g.Attribute("flipH")?.Value is "1" or "true"?-1:1,g.Attribute("flipV")?.Value is "1" or "true"?-1:1)*Scale(w/cw,h/ch)*T(-cx-cw/2,-cy-ch/2);
  }
  var t=Transform(shape)??(fallback==null?null:Transform(fallback));
  double sx=Number(t?.Element(A+"off")?.Attribute("x")),sy=Number(t?.Element(A+"off")?.Attribute("y")),sw=Number(t?.Element(A+"ext")?.Attribute("cx"),9144000),sh=Number(t?.Element(A+"ext")?.Attribute("cy"),685800);
  sw=Math.Clamp(sw,1,1e10);sh=Math.Clamp(sh,1,1e10);
  var own=T(sx+sw/2,sy+sh/2)*Rotate(Number(t?.Attribute("rot"))/60000)*Scale(t?.Attribute("flipH")?.Value is "1" or "true"?-1:1,t?.Attribute("flipV")?.Value is "1" or "true"?-1:1)*T(-sw/2,-sh/2);
  var complete=matrix*own;var center=complete.Point(sw/2,sh/2);double width=sw*Math.Sqrt(complete.A*complete.A+complete.B*complete.B),height=sh*Math.Sqrt(complete.C*complete.C+complete.D*complete.D);
  var body=shape.Element(P+"txBody")?.Element(A+"bodyPr")??fallback?.Element(P+"txBody")?.Element(A+"bodyPr");
  double scaleX=Math.Sqrt(matrix.A*matrix.A+matrix.B*matrix.B),scaleY=Math.Sqrt(matrix.C*matrix.C+matrix.D*matrix.D);
  var norm=body?.Element(A+"normAutofit");double fontScale=Math.Clamp(Percent(norm?.Attribute("fontScale"),1),.001,1);
  var crop=shape.Element(P+"blipFill")?.Element(A+"srcRect");
  return new(center.X-width/2,center.Y-height/2,width,height,Math.Atan2(complete.B,complete.A)*180/Math.PI,complete.A*complete.D-complete.B*complete.C<0,12700*scaleY*fontScale,
   Math.Max(0,Number(body?.Attribute("lIns"),91440)*scaleX),Math.Max(0,Number(body?.Attribute("tIns"),45720)*scaleY),Math.Max(0,Number(body?.Attribute("rIns"),91440)*scaleX),Math.Max(0,Number(body?.Attribute("bIns"),45720)*scaleY),body?.Attribute("anchor")?.Value??"t",norm!=null,
   new(Math.Clamp(Percent(crop?.Attribute("l"),0),0,.99),Math.Clamp(Percent(crop?.Attribute("t"),0),0,.99),Math.Clamp(Percent(crop?.Attribute("r"),0),0,.99),Math.Clamp(Percent(crop?.Attribute("b"),0),0,.99)));
 }
 public static XElement? Placeholder(XElement shape,XElement? parent)
 {
  var ph=shape.Descendants(P+"ph").FirstOrDefault();if(ph==null||parent==null)return null;var idx=ph.Attribute("idx")?.Value??"0";var type=ph.Attribute("type")?.Value??"body";
  var candidates=parent.Descendants(P+"sp").Where(x=>x.Descendants(P+"ph").Any()).ToArray();
  return candidates.FirstOrDefault(x=>(x.Descendants(P+"ph").First().Attribute("idx")?.Value??"0")==idx)??candidates.FirstOrDefault(x=>(x.Descendants(P+"ph").First().Attribute("type")?.Value??"body")==type);
 }
 public static double PointSize(LocalOfficeParagraph paragraph,XElement shape,XElement? fallback)
 {
  int level=(int)Math.Clamp(Number(paragraph.Element.Element(A+"pPr")?.Attribute("lvl")),0,8)+1;
  var candidates=new[]{paragraph.Element.Elements(A+"r").Select(r=>r.Element(A+"rPr")).FirstOrDefault(x=>x?.Attribute("sz")!=null),paragraph.Element.Element(A+"pPr")?.Element(A+"defRPr"),shape.Element(P+"txBody")?.Element(A+"lstStyle")?.Element(A+$"lvl{level}pPr")?.Element(A+"defRPr"),fallback?.Element(P+"txBody")?.Element(A+"lstStyle")?.Element(A+$"lvl{level}pPr")?.Element(A+"defRPr"),fallback?.Descendants(A+"defRPr").FirstOrDefault()};
  var found=candidates.FirstOrDefault(x=>x?.Attribute("sz")!=null);return found==null?paragraph.Size:Math.Clamp(Number(found.Attribute("sz"),paragraph.Size*100)/100,.25,400);
 }
 public static double Fit(double availableWidth,double availableHeight,double width,double height)=>availableWidth<=0||availableHeight<=0||width<=0||height<=0||!double.IsFinite(availableWidth+availableHeight+width+height)?1:Math.Min(availableWidth/width,availableHeight/height);
}
