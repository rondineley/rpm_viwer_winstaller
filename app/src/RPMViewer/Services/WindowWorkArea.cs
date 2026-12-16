using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
namespace RPMViewer.Services;

/// <summary>Constrain borderless maximization to the current monitor's work area, in physical pixels.</summary>
public static class WindowWorkArea
{
 [StructLayout(LayoutKind.Sequential)] struct Point { public int X,Y; }
 [StructLayout(LayoutKind.Sequential)] struct Rect { public int Left,Top,Right,Bottom; }
 [StructLayout(LayoutKind.Sequential)] struct MinMaxInfo { public Point Reserved,MaxSize,MaxPosition,MinTrackSize,MaxTrackSize; }
 [StructLayout(LayoutKind.Sequential)] struct MonitorInfo { public int Size; public Rect Monitor,Work; public int Flags; }
 [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr handle,uint flags);
 [DllImport("user32.dll",CharSet=CharSet.Auto)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool GetMonitorInfo(IntPtr monitor,ref MonitorInfo info);
 public static void Attach(Window window)
 {
  var source=HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);
  if(source==null)return;
  IntPtr Hook(IntPtr hwnd,int message,IntPtr wParam,IntPtr lParam,ref bool handled)
  {
   if(message!=0x0024||lParam==IntPtr.Zero)return IntPtr.Zero; // WM_GETMINMAXINFO
   try
   {
   var monitor=MonitorFromWindow(hwnd,2); // nearest monitor, including negative screen coordinates
   var info=new MonitorInfo{Size=Marshal.SizeOf<MonitorInfo>()};
   if(monitor==IntPtr.Zero||!GetMonitorInfo(monitor,ref info))return IntPtr.Zero;
   var limits=Marshal.PtrToStructure<MinMaxInfo>(lParam);
   var bounds=WorkAreaBounds.FromRectangles(info.Monitor.Left,info.Monitor.Top,info.Work.Left,info.Work.Top,info.Work.Right,info.Work.Bottom);
   limits.MaxPosition.X=bounds.X;limits.MaxPosition.Y=bounds.Y;
   limits.MaxSize.X=bounds.Width;limits.MaxSize.Y=bounds.Height;
   limits.MaxTrackSize=limits.MaxSize;
   // A minimum size larger than a small/high-DPI screen must not force controls off-screen.
   limits.MinTrackSize.X=Math.Min(limits.MinTrackSize.X,limits.MaxSize.X);
   limits.MinTrackSize.Y=Math.Min(limits.MinTrackSize.Y,limits.MaxSize.Y);
   Marshal.StructureToPtr(limits,lParam,false);handled=true;return IntPtr.Zero;
   }
   catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("Falha ao calcular área útil; mantendo limites do Windows.",ex);return IntPtr.Zero;}
  }
  source.AddHook(Hook);
  window.Closed+=(_,_)=>{try{source.RemoveHook(Hook);}catch(ObjectDisposedException){}};
 }
}
