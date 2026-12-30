using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
namespace RPMViewer.Services;
/// <summary>Resize a per-pixel window without WindowChrome changing its composition target.</summary>
internal static class TransparentWindowResize
{
 [StructLayout(LayoutKind.Sequential)] struct Rect {public int Left,Top,Right,Bottom;}
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool GetWindowRect(nint window,out Rect rect);
 public static void Attach(Window window)
 {
  var source=HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);if(source==null)return;
  nint Hook(nint hwnd,int message,nint wp,nint lp,ref bool handled)
  {
   if(window.ResizeMode is not (ResizeMode.CanResize or ResizeMode.CanResizeWithGrip)||message!=0x0084||window.WindowState!=WindowState.Normal||!GetWindowRect(hwnd,out var rect))return 0;
   var dpi=VisualTreeHelper.GetDpi(window);int x=unchecked((short)((long)lp&65535)),y=unchecked((short)(((long)lp>>16)&65535));
   int hit=WindowResizeGeometry.Hit(x-rect.Left,y-rect.Top,rect.Right-rect.Left,rect.Bottom-rect.Top,6*dpi.DpiScaleX,24*dpi.DpiScaleY);
   if(hit!=0){handled=true;return hit;}return 0;
  }
  source.AddHook(Hook);window.Closed+=(_,_)=>{try{source.RemoveHook(Hook);}catch(ObjectDisposedException){}};
 }
}
