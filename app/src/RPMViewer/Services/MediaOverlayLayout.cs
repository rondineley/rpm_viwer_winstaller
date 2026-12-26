namespace RPMViewer.Services;

public static class MediaOverlayLayout
{
 public readonly record struct Box(double X,double Y,double Width,double Height);
 public static (Box Controls,Box Information) Calculate(double width,double height,double controlsWidth=600,double controlsHeight=48)
 {
  double w=Math.Max(1,width-24),h=Math.Min(controlsHeight,Math.Max(1,height-24));
  double cw=Math.Min(controlsWidth,w),cx=Math.Max(0,width-12-cw),cy=Math.Max(0,height-12-h);
  double available=cx-24,ih=Math.Min(44,Math.Max(1,height-24));
  bool stacked=available<240;
  double iw=Math.Min(600,stacked?w:available);
  double iy=stacked?Math.Max(0,cy-8-ih):Math.Max(0,height-12-ih);
  return (new(cx,cy,cw,h),new(Math.Min(12,Math.Max(0,width-iw)),iy,iw,ih));
 }
}
