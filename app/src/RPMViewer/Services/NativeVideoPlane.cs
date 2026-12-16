using System.ComponentModel;
using System.Runtime.InteropServices;
namespace RPMViewer.Services;
/// <summary>A complete video plane inside LibVLCSharp's existing clipping HWND.
/// Pan changes a child-window position; it never changes decoder crop or restarts playback.</summary>
internal sealed class NativeVideoPlane : IDisposable
{
 public nint Handle {get;private set;}
 readonly nint parent;
 (int X,int Y,int Width,int Height)? last;
 public NativeVideoPlane(nint parent)
 {
  if(parent==0)throw new InvalidOperationException("A superfície de vídeo ainda não está disponível.");
  this.parent=parent;
  GetClientRect(parent,out var rect);
  Handle=CreateWindowEx(0,"STATIC","",0x40000000u|0x10000000u|0x04000000u|0x02000000u,0,0,Math.Max(1,rect.Right),Math.Max(1,rect.Bottom),parent,0,0,0);
  if(Handle==0)throw new Win32Exception(Marshal.GetLastWin32Error(),"Não foi possível criar a área de zoom do vídeo.");
  // No opaque full-viewport native window while VLC discovers the video size.
  ApplyClip(0,0,0,0);
 }
 public void Place(int x,int y,int width,int height)
 {
  if(Handle==0)return;
  if(last!=(x,y,width,height))
  {
   if(!SetWindowPos(Handle,0,x,y,Math.Max(1,width),Math.Max(1,height),0x0004|0x0010))throw new Win32Exception(Marshal.GetLastWin32Error());
   last=(x,y,width,height);
  }
  RefreshClip();
 }
 public void RefreshClip()
 {
  if(Handle==0)return;
  if(last is not {} placement){ApplyClip(0,0,0,0);return;}
  var (x,y,width,height)=placement;
  // Keep the host HWND stationary. Only its native clip and child plane change;
  // WPF layout and VLC must not independently move the host on every zoom frame.
  GetClientRect(parent,out var bounds);
  var clip=MediaZoomGeometry.PlaneClip(x,y,width,height,bounds.Right,bounds.Bottom);
  ApplyClip(clip.Left,clip.Top,clip.Right,clip.Bottom);
 }
 void ApplyClip(int left,int top,int right,int bottom)
 {
  var region=CreateRectRgn(left,top,right,bottom);
  if(region==0)throw new Win32Exception(Marshal.GetLastWin32Error());
  var existing=CreateRectRgn(0,0,0,0);
  try
  {
   // HwndHost may replace its region during layout. Compare the actual OS region,
   // never a cached rectangle that can silently become stale after zoom/resize.
   if(existing!=0&&GetWindowRgn(parent,existing)!=0&&EqualRgn(region,existing))return;
   if(SetWindowRgn(parent,region,true)==0)throw new Win32Exception(Marshal.GetLastWin32Error());
   region=0; // Ownership transferred to Windows.
  }
  finally{if(region!=0)DeleteObject(region);if(existing!=0)DeleteObject(existing);}
 }
 public void Dispose(){var handle=Handle;Handle=0;if(handle!=0&&IsWindow(handle))DestroyWindow(handle);if(IsWindow(parent))SetWindowRgn(parent,0,true);}
 [DllImport("gdi32.dll",SetLastError=true)] static extern nint CreateRectRgn(int left,int top,int right,int bottom);
 [DllImport("gdi32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool DeleteObject(nint value);
 [DllImport("gdi32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool EqualRgn(nint first,nint second);
 [DllImport("user32.dll")] static extern int GetWindowRgn(nint handle,nint region);
 [DllImport("user32.dll",SetLastError=true)] static extern int SetWindowRgn(nint handle,nint region,[MarshalAs(UnmanagedType.Bool)] bool redraw);
 [StructLayout(LayoutKind.Sequential)] struct Rect {public int Left,Top,Right,Bottom;}
 [DllImport("user32.dll",EntryPoint="CreateWindowExW",CharSet=CharSet.Unicode,SetLastError=true)] static extern nint CreateWindowEx(uint extended,string cls,string name,uint style,int x,int y,int width,int height,nint parent,nint menu,nint instance,nint parameter);
 [DllImport("user32.dll",SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SetWindowPos(nint handle,nint after,int x,int y,int width,int height,uint flags);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool GetClientRect(nint handle,out Rect rect);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool IsWindow(nint handle);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool DestroyWindow(nint handle);
}
