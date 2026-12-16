using System.ComponentModel;
using System.Runtime.InteropServices;
namespace RPMViewer.Services;
/// <summary>A complete video plane inside the bounded VideoSurface HWND.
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
 }
 public void Place(int x,int y,int width,int height)
 {
  if(Handle==0)return;
  if(!GetClientRect(parent,out var client))throw new Win32Exception(Marshal.GetLastWin32Error());
  (x,y,width,height)=MediaZoomGeometry.CoverHost(x,y,width,height,client.Right,client.Bottom);
  if(last!=(x,y,width,height))
  {
   if(!SetWindowPos(Handle,0,x,y,width,height,0x0004|0x0010|0x0100))throw new Win32Exception(Marshal.GetLastWin32Error());
   last=(x,y,width,height);
  }
 }
 public void Dispose(){var handle=Handle;Handle=0;if(handle!=0&&IsWindow(handle))DestroyWindow(handle);}
 [StructLayout(LayoutKind.Sequential)] struct Rect {public int Left,Top,Right,Bottom;}
 [DllImport("user32.dll",EntryPoint="CreateWindowExW",CharSet=CharSet.Unicode,SetLastError=true)] static extern nint CreateWindowEx(uint extended,string cls,string name,uint style,int x,int y,int width,int height,nint parent,nint menu,nint instance,nint parameter);
 [DllImport("user32.dll",SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SetWindowPos(nint handle,nint after,int x,int y,int width,int height,uint flags);
 [DllImport("user32.dll",SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool GetClientRect(nint handle,out Rect rect);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool IsWindow(nint handle);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool DestroyWindow(nint handle);
}
