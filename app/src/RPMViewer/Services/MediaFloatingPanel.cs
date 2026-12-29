using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Media;

namespace RPMViewer.Services;

/// <summary>Owned overlay above native video; never reserves viewer layout space.</summary>
internal sealed class MediaFloatingPanel : IDisposable
{
 readonly Window window;
 readonly bool passive,clear,behindOverlays,opaque;
 bool closed,glass,positioning;
 bool? appliedGlass;
 (int Width,int Height,int Radius)? roundedRegion;
 public MediaFloatingPanel(Window owner,FrameworkElement content,bool passive=false,KeyEventHandler? keys=null,bool clear=false,bool behindOverlays=false,bool opaque=false)
 {
  this.passive=passive;this.clear=clear;this.behindOverlays=behindOverlays;this.opaque=opaque;
  window=new Window{Owner=owner,Content=content,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
   AllowsTransparency=passive||clear,Background=Brushes.Transparent,ShowInTaskbar=false,ShowActivated=false,
   Width=1,Height=1,Title=passive?"RPM Viewer · Informações":"RPM Viewer · Reprodução"};
  if(keys!=null)window.PreviewKeyDown+=keys;
  window.SourceInitialized+=(_,_)=>
  {
   MediaCaptionInput.Attach(window);
   var hwnd=new WindowInteropHelper(window).Handle;
   SetWindowLongPtr(hwnd,-20,GetWindowLongPtr(hwnd,-20)|(nint)(0x08000000|(passive?0x20:0)));
   if(!passive&&!clear&&!opaque)DesktopBackdrop.Watch(window,()=>{appliedGlass=null;ApplyGlass();});
   ApplyGlass();
  };
  window.Closed+=(_,_)=>{closed=true;if(!passive&&!clear&&!opaque)DesktopBackdrop.Apply(window,false);};
 }
 public nint Handle=>new WindowInteropHelper(window).Handle;
 public void SetGlass(bool enabled){glass=enabled;ApplyGlass();}
 void ApplyGlass()
 {
  if(opaque){window.Background=Brushes.Black;return;}
  if(clear){window.Background=Brushes.Transparent;return;}
  if(closed||passive||new WindowInteropHelper(window).Handle==0||appliedGlass==glass)return;
  appliedGlass=glass;
  bool blur=DesktopBackdrop.Apply(window,glass,true);
  window.Background=new SolidColorBrush(blur?Color.FromArgb((byte)(DesktopBackdrop.UsesSystemAcrylic(window)?90:156),12,13,18):Color.FromRgb(15,16,19));
  DesktopBackdrop.ApplyCorners(window);
 }
 public void Place(FrameworkElement anchor,double left,double top,double width,double height)
 {
  if(positioning)return;positioning=true;
  try
  {
  if(closed||!anchor.IsVisible||PresentationSource.FromVisual(anchor) is not {} source||window.Owner.WindowState==WindowState.Minimized)
  {Hide();return;}
  var screen=source.CompositionTarget.TransformFromDevice.Transform(anchor.PointToScreen(new Point(left,top)));
  if(Math.Abs(window.Left-screen.X)>.1||double.IsNaN(window.Left))window.Left=screen.X;
  if(Math.Abs(window.Top-screen.Y)>.1||double.IsNaN(window.Top))window.Top=screen.Y;
  if(Math.Abs(window.Width-width)>.1)window.Width=Math.Max(1,width);
  if(Math.Abs(window.Height-height)>.1)window.Height=Math.Max(1,height);
  if(!window.IsVisible)window.Show();
  if(opaque)window.UpdateLayout();
  if(behindOverlays)
  {
   var hwnd=new WindowInteropHelper(window).Handle;var owner=new WindowInteropHelper(window.Owner).Handle;
   var lowest=GetWindow(owner,3); // GW_HWNDPREV: the nearest window above the owner.
   if(lowest!=0&&lowest!=hwnd&&GetWindow(lowest,4)==owner)
    SetWindowPos(hwnd,lowest,0,0,0,0,0x0001|0x0002|0x0010|0x0200);
  }
  RoundPanel();
  }
  finally{positioning=false;}
 }
 void RoundPanel()
 {
  if(passive||clear||opaque||closed)return;
  var dpi=VisualTreeHelper.GetDpi(window);
  var size=((int)Math.Round(window.ActualWidth*dpi.DpiScaleX),(int)Math.Round(window.ActualHeight*dpi.DpiScaleY),(int)Math.Round(32*dpi.DpiScaleX));
  if(size==roundedRegion||size.Item1<=0||size.Item2<=0)return;
  var region=CreateRoundRectRgn(0,0,size.Item1+1,size.Item2+1,size.Item3,size.Item3);
  if(region==0)return;
  // SetWindowRgn transfers ownership only on success; never delete a transferred region.
  if(SetWindowRgn(new WindowInteropHelper(window).Handle,region,true)==0)DeleteObject(region);
  else roundedRegion=size;
 }
 public void Hide(){if(!closed&&window.IsVisible)window.Hide();}
 public void Dispose(){if(!closed){window.Content=null;window.Close();}}
 [DllImport("user32.dll")] static extern nint GetWindow(nint window,uint command);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SetWindowPos(nint hwnd,nint after,int x,int y,int width,int height,uint flags);
 [DllImport("gdi32.dll")] static extern nint CreateRoundRectRgn(int left,int top,int right,int bottom,int ellipseWidth,int ellipseHeight);
 [DllImport("user32.dll")] static extern int SetWindowRgn(nint hwnd,nint region,[MarshalAs(UnmanagedType.Bool)] bool redraw);
 [DllImport("gdi32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool DeleteObject(nint handle);
 [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")] static extern nint GetWindowLongPtr(nint hwnd,int index);
 [DllImport("user32.dll",EntryPoint="SetWindowLongPtrW")] static extern nint SetWindowLongPtr(nint hwnd,int index,nint value);
}
