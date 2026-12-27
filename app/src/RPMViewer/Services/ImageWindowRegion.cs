using System.Runtime.InteropServices;
namespace RPMViewer.Services;

/// <summary>Confines native browser airspace to the photo instead of the whole viewport.</summary>
internal sealed class ImageWindowRegion : IDisposable
{
 [StructLayout(LayoutKind.Sequential)] struct Rect {public int Left,Top,Right,Bottom;}
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool GetClientRect(nint window,out Rect rect);
 [DllImport("user32.dll")] static extern int SetWindowRgn(nint window,nint region,[MarshalAs(UnmanagedType.Bool)] bool redraw);
 [DllImport("gdi32.dll")] static extern nint CreateRectRgn(int left,int top,int right,int bottom);
 [DllImport("gdi32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool DeleteObject(nint region);
 readonly Func<nint> getHandle;
 (nint Handle,ImageViewportClip.Pixels Bounds)? applied;
 public ImageViewportClip? Clip {get;private set;}
 bool disposed;
 public ImageWindowRegion(Func<nint> getHandle){this.getHandle=getHandle;}
 public void HideUntilReady(){Clip=null;Apply(default);}
 public void Update(ImageViewportClip clip)
 {
  if(disposed)return;Clip=clip;var handle=getHandle();
  if(handle!=0&&GetClientRect(handle,out var rect))Apply(clip.ToPixels(rect.Right-rect.Left,rect.Bottom-rect.Top));
 }
 void Apply(ImageViewportClip.Pixels bounds)
 {
  if(disposed)return;var handle=getHandle();if(handle==0||applied==(handle,bounds))return;
  var region=CreateRectRgn(bounds.Left,bounds.Top,bounds.Right,bounds.Bottom);
  if(region==0){AppLog.Write("Não foi possível criar região da imagem.");return;}
  // Windows owns the GDI region after success. Delete only on failure.
  if(SetWindowRgn(handle,region,true)==0){DeleteObject(region);AppLog.Write("Não foi possível aplicar região da imagem.");}
  else applied=(handle,bounds);
 }
 public void Restore()
 {if(disposed)return;var handle=getHandle();if(handle!=0)SetWindowRgn(handle,0,true);applied=null;Clip=null;}
 public void Dispose(){if(disposed)return;Restore();disposed=true;}
}
