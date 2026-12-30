using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
namespace RPMViewer.Services;
/// <summary>Uniform dark veil over the real desktop. Foreground media live in owned windows,
/// so the veil never changes their opacity. No screen capture or compositor blur.</summary>
internal static class DimmedBackdrop
{
 const long Layered=0x80000;static readonly Dictionary<Window,bool> active=new();
 [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")] static extern nint GetStyle(nint hwnd,int index);
 [DllImport("user32.dll",EntryPoint="SetWindowLongPtrW",SetLastError=true)] static extern nint SetStyle(nint hwnd,int index,nint value);
 [DllImport("user32.dll",SetLastError=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SetLayeredWindowAttributes(nint hwnd,uint color,byte alpha,uint flags);
 [DllImport("user32.dll")] static extern bool RedrawWindow(nint hwnd,nint rect,nint region,uint flags);
 public static bool IsActive(Window window)=>active.ContainsKey(window);
 public static bool Apply(Window window,bool enabled,double percent=85)
 {
  var hwnd=new WindowInteropHelper(window).Handle;if(hwnd==0)return false;
  if(!enabled)
  {
   if(active.Remove(window,out bool wasLayered)){SetLayeredWindowAttributes(hwnd,0,255,2);if(!wasLayered)SetStyle(hwnd,-20,(nint)((long)GetStyle(hwnd,-20)&~Layered));RedrawWindow(hwnd,0,0,0x581);}
   return false;
  }
  var style=(long)GetStyle(hwnd,-20);if(!active.ContainsKey(window)){active[window]=(style&Layered)!=0;window.Closed+=(_,_)=>active.Remove(window);}
  if((style&Layered)==0)SetStyle(hwnd,-20,(nint)(style|Layered));
  byte alpha=MediaStageLayout.DimAlpha(percent);
  if(SetLayeredWindowAttributes(hwnd,0,alpha,2))return true;
  Apply(window,false);return false;
 }
}
