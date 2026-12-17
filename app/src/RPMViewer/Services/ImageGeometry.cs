namespace RPMViewer.Services;
public static class ImageGeometry
{
 public static double TopOffset(double height,double scale,double viewportHeight)=>(height*scale-viewportHeight)/2;
 public static double FitScale(double width,double height,double viewportWidth,double viewportHeight,int angle,bool fill=false)
 {
  if(width<=0||height<=0||viewportWidth<=0||viewportHeight<=0)return 1;
  if(Math.Abs(angle%180)==90)(width,height)=(height,width);
  return fill?Math.Max(viewportWidth/width,viewportHeight/height):Math.Min(viewportWidth/width,viewportHeight/height);
 }
 public static (double Width,double Height) RotatedSize(double width,double height,int angle)
  =>Math.Abs(angle%180)==90?(height,width):(width,height);
}
