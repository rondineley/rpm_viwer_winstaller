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
 readonly bool passive;
 bool closed,glass,positioning;
 bool? appliedGlass;
 public MediaFloatingPanel(Window owner,FrameworkElement content,bool passive=false,KeyEventHandler? keys=null)
 {
  this.passive=passive;
  window=new Window{Owner=owner,Content=content,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
   AllowsTransparency=passive,Background=Brushes.Transparent,ShowInTaskbar=false,ShowActivated=false,
   Width=1,Height=1,Title=passive?"RPM Viewer · Informações":"RPM Viewer · Reprodução"};
  if(keys!=null)window.PreviewKeyDown+=keys;
  window.SourceInitialized+=(_,_)=>
  {
   MediaCaptionInput.Attach(window);
   var hwnd=new WindowInteropHelper(window).Handle;
   SetWindowLongPtr(hwnd,-20,GetWindowLongPtr(hwnd,-20)|(nint)(0x08000000|(passive?0x20:0)));
   ApplyGlass();
  };
  window.Closed+=(_,_)=>{closed=true;if(!passive)DesktopBackdrop.Apply(window,false);};
 }
 public void SetGlass(bool enabled){glass=enabled;ApplyGlass();}
 void ApplyGlass()
 {
  if(closed||passive||new WindowInteropHelper(window).Handle==0||appliedGlass==glass)return;
  appliedGlass=glass;
  bool blur=DesktopBackdrop.Apply(window,glass);
  window.Background=new SolidColorBrush(blur?Color.FromArgb(70,8,9,11):Color.FromRgb(15,16,19));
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
  }
  finally{positioning=false;}
 }
 public void Hide(){if(!closed&&window.IsVisible)window.Hide();}
 public void Dispose(){if(!closed){window.Content=null;window.Close();}}
 [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")] static extern nint GetWindowLongPtr(nint hwnd,int index);
 [DllImport("user32.dll",EntryPoint="SetWindowLongPtrW")] static extern nint SetWindowLongPtr(nint hwnd,int index,nint value);
}
