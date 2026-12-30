namespace RPMViewer.Services;
public static class WindowResizeGeometry
{
 public static int Hit(double x,double y,double width,double height,double edge,double caption)
 {
  if(x<0||y<0||x>=width||y>=height||width<=0||height<=0)return 0;
  bool left=x<edge,right=x>=width-edge,top=y<edge,bottom=y>=height-edge;
  // Keep the top-right caption controls clickable, including their outermost pixels.
  if(y<caption&&x>=width-110*caption/24)return 0;
  if(top&&left)return 13;if(top&&right)return 14;if(bottom&&left)return 16;if(bottom&&right)return 17;
  return left?10:right?11:top?12:bottom?15:0;
 }
}
