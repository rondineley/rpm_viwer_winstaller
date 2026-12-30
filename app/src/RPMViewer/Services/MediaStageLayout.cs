namespace RPMViewer.Services;
public static class MediaStageLayout
{
 public static double OverlayHeight(double width,double height,bool filmstrip,bool video)=>filmstrip&&width<(video?1770:1570)?Math.Max(1,height-88):height;
 public static uint DimTint(double percent)=>((uint)DimAlpha(percent)<<24)|0x001C201A;
 public static byte DimAlpha(double percent)=>(byte)Math.Round(Math.Clamp(double.IsFinite(percent)?percent:60,20,95)/100*255);
 public static bool InputRoot(nint owner,nint media,nint root)=>owner!=0&&(root==owner||media!=0&&root==media);
}
