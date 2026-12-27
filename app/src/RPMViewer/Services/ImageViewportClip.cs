using System.Globalization;
namespace RPMViewer.Services;

/// <summary>Bounds reported by the local image page, in CSS pixels.</summary>
public readonly record struct ImageViewportClip(double Left,double Top,double Right,double Bottom,double ViewWidth,double ViewHeight)
{
 public readonly record struct Pixels(int Left,int Top,int Right,int Bottom);
 public static bool TryParse(string message,out ImageViewportClip clip)
 {
  clip=default;if(!message.StartsWith("clip:",StringComparison.Ordinal))return false;
  var parts=message[5..].Split(',');if(parts.Length!=6)return false;
  var numbers=new double[6];
  for(int i=0;i<6;i++)if(!double.TryParse(parts[i],NumberStyles.Float,CultureInfo.InvariantCulture,out numbers[i])||!double.IsFinite(numbers[i]))return false;
  if(numbers[4]<=0||numbers[5]<=0||numbers[2]<numbers[0]||numbers[3]<numbers[1])return false;
  clip=new(numbers[0],numbers[1],numbers[2],numbers[3],numbers[4],numbers[5]);return true;
 }
 public Pixels ToPixels(int width,int height)
 {
  width=Math.Max(0,width);height=Math.Max(0,height);
  if(ViewWidth<=0||ViewHeight<=0)return default;
  int left=(int)Math.Floor(Math.Clamp(Left/ViewWidth,0,1)*width);
  int top=(int)Math.Floor(Math.Clamp(Top/ViewHeight,0,1)*height);
  int right=(int)Math.Ceiling(Math.Clamp(Right/ViewWidth,0,1)*width);
  int bottom=(int)Math.Ceiling(Math.Clamp(Bottom/ViewHeight,0,1)*height);
  return new(left,top,Math.Max(left,right),Math.Max(top,bottom));
 }
 public bool Contains(double x,double y)=>x>=Math.Max(0,Left)&&x<Math.Min(ViewWidth,Right)&&y>=Math.Max(0,Top)&&y<Math.Min(ViewHeight,Bottom);
}
