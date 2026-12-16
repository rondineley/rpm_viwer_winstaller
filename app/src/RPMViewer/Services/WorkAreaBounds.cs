namespace RPMViewer.Services;
public readonly record struct WorkAreaBounds(int X,int Y,int Width,int Height)
{
 public static WorkAreaBounds FromRectangles(int monitorLeft,int monitorTop,int workLeft,int workTop,int workRight,int workBottom)
  =>new(workLeft-monitorLeft,workTop-monitorTop,Math.Max(1,workRight-workLeft),Math.Max(1,workBottom-workTop));
}
