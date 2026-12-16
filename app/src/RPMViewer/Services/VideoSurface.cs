using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace RPMViewer.Services;

/// <summary>A native host confined to the visible video rectangle. No full-viewport
/// native airspace or separate overlay window. Layout and native placement share the UI thread.</summary>
public sealed class VideoSurface : HwndHost
{
 protected override HandleRef BuildWindowCore(HandleRef parent)
 {
  var handle=CreateWindowEx(0,"STATIC","",0x40000000u|0x10000000u|0x02000000u|0x04000000u,0,0,1,1,parent.Handle,0,0,0);
  if(handle==0)throw new Win32Exception(Marshal.GetLastWin32Error());
  return new HandleRef(this,handle);
 }
 protected override void OnWindowPositionChanged(Rect bounds)
 {
  if(Handle==0)return;
  // Synchronous: do not queue a host resize that races the child video's position.
  if(!SetWindowPos(Handle,0,(int)Math.Round(bounds.X),(int)Math.Round(bounds.Y),Math.Max(1,(int)Math.Round(bounds.Width)),Math.Max(1,(int)Math.Round(bounds.Height)),0x0004|0x0010|0x0100))
   throw new Win32Exception(Marshal.GetLastWin32Error());
 }
 protected override void DestroyWindowCore(HandleRef window)=>DestroyWindow(window.Handle);
 [DllImport("user32.dll",EntryPoint="CreateWindowExW",CharSet=CharSet.Unicode,SetLastError=true)] static extern nint CreateWindowEx(uint extended,string cls,string name,uint style,int x,int y,int width,int height,nint parent,nint menu,nint instance,nint parameter);
 [DllImport("user32.dll",SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SetWindowPos(nint handle,nint after,int x,int y,int width,int height,uint flags);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool DestroyWindow(nint handle);
}
