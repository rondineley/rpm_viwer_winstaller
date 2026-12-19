using System.Windows;
using System.Windows.Interop;

namespace RPMViewer.Services;

/// <summary>Keep the floating toolbar from stealing activation on its first click.</summary>
internal static class MediaCaptionInput
{
 public static void Attach(Window window)
 {
  var source=HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);
  if(source==null)return;
  nint Hook(nint hwnd,int message,nint wParam,nint lParam,ref bool handled)
  {
   if(message!=0x0021)return 0; // WM_MOUSEACTIVATE
   // MA_NOACTIVATE forwards the original mouse press. Never use an ANDEAT result.
   handled=true;return 3;
  }
  source.AddHook(Hook);
  window.Closed+=(_,_)=>{try{source.RemoveHook(Hook);}catch(ObjectDisposedException){}};
 }
}
