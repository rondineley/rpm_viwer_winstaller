namespace RPMViewer.Services;
/// <summary>Image-style zoom in DIP/source-pixel units; independent of WPF and native output.</summary>
public static class MediaZoomGeometry
{
 // Exact critically damped response. Starts without a velocity jump, retains
 // velocity between wheel events and decelerates toward the destination.
 public static (double Value,double Velocity) Damped(double value,double velocity,double target,double seconds)
 {
  double t=Math.Clamp(seconds,0,.1),frequency=28,error=value-target;
  double c=velocity+frequency*error,e=Math.Exp(-frequency*t);
  return (target+(error+c*t)*e,(velocity-frequency*c*t)*e);
 }
 // Time-based easing: the same response at 30, 60 or 144 frames per second.
 public static double SmoothFraction(double seconds)=>1-Math.Exp(-Math.Clamp(seconds,0,.1)/.095);
 public static (double X,double Y) AnchorTarget(double currentScale,double x,double y,double targetScale,double anchorX,double anchorY)=>
  (anchorX-(anchorX-x)*targetScale/currentScale,anchorY-(anchorY-y)*targetScale/currentScale);
 public readonly record struct View(double Left,double Top,double Width,double Height,string? Crop)
 {public bool Visible=>Width>0&&Height>0;}
 public static (double Scale,double X,double Y) At(double scale,double x,double y,double anchorX,double anchorY,int delta,double maximum=30)
 {
  double next=Math.Clamp(scale*Math.Pow(1.1,delta/120d),.01,Math.Clamp(maximum,.01,30));
  return (next,anchorX-(anchorX-x)*next/scale,anchorY-(anchorY-y)*next/scale);
 }
 public static (uint Width,uint Height) DisplaySize(uint width,uint height,uint sarNum,uint sarDen,int orientation)
 {
  double aspect=sarNum>0&&sarDen>0?Math.Clamp((double)sarNum/sarDen,.01,100):1;
  uint w=(uint)Math.Clamp(Math.Round(width*aspect),1,65535),h=Math.Clamp(height,1u,65535u);
  return orientation>=4&&orientation<=7?(h,w):(w,h);
 }
 public static double MaximumVideoScale(uint width,uint height,double dpiX,double dpiY)=>Math.Min(30,8192/Math.Max(width*dpiX,height*dpiY));
 // WPF rounds the host separately from the video plane. Cover its measured
 // client pixels so a one-pixel STATIC background cannot show at an edge.
 public static (int X,int Y,int Width,int Height) CoverHost(int x,int y,int width,int height,int hostWidth,int hostHeight)
 {
  x=Math.Min(0,x);y=Math.Min(0,y);
  return (x,y,Math.Max(Math.Max(1,width),hostWidth-x),Math.Max(Math.Max(1,height),hostHeight-y));
 }
 public static (int X,int Y,int Width,int Height) StationaryPlane(uint width,uint height,double vw,double vh,double scale,double x,double y,double dpiX,double dpiY)
 {
  int left=(int)Math.Round(((vw-width*scale)/2+x)*dpiX),top=(int)Math.Round(((vh-height*scale)/2+y)*dpiY);
  return (left,top,Math.Max(1,(int)Math.Round(width*scale*dpiX)),Math.Max(1,(int)Math.Round(height*scale*dpiY)));
 }
 public static (int Left,int Top,int Right,int Bottom) PlaneClip(int x,int y,int width,int height,int viewportWidth,int viewportHeight)=>
  (Math.Clamp(x,0,Math.Max(0,viewportWidth)),Math.Clamp(y,0,Math.Max(0,viewportHeight)),Math.Clamp(x+width,0,Math.Max(0,viewportWidth)),Math.Clamp(y+height,0,Math.Max(0,viewportHeight)));
 public static (int X,int Y,int Width,int Height) NativePlane(uint width,uint height,double vw,double vh,double scale,double x,double y,double dpiX,double dpiY)
 {
  var view=Visible(width,height,vw,vh,scale,x,y);
  double left=(vw-width*scale)/2+x,top=(vh-height*scale)/2+y;
  return ((int)Math.Round((left-view.Left)*dpiX),(int)Math.Round((top-view.Top)*dpiY),Math.Max(1,(int)Math.Round(width*scale*dpiX)),Math.Max(1,(int)Math.Round(height*scale*dpiY)));
 }
 public static View Visible(uint width,uint height,double vw,double vh,double scale,double x,double y)
 {
  if(width==0||height==0||vw<=0||vh<=0||!double.IsFinite(scale)||scale<=0)return default;
  double left=(vw-width*scale)/2+x,top=(vh-height*scale)/2+y;
  double l=Math.Max(0,left),t=Math.Max(0,top),r=Math.Min(vw,left+width*scale),b=Math.Min(vh,top+height*scale);
  if(r<=l||b<=t)return default;
  // Round the visible source window outwards; never place a child HWND outside the viewport.
  uint sx=(uint)Math.Clamp(Math.Floor((l-left)/scale),0,width-1),sy=(uint)Math.Clamp(Math.Floor((t-top)/scale),0,height-1);
  uint ex=(uint)Math.Clamp(Math.Ceiling((r-left)/scale),sx+1,width),ey=(uint)Math.Clamp(Math.Ceiling((b-top)/scale),sy+1,height);
  string? crop=sx==0&&sy==0&&ex==width&&ey==height?null:FormattableString.Invariant($"{ex-sx}x{ey-sy}+{sx}+{sy}");
  return new(l,t,r-l,b-t,crop);
 }
}
