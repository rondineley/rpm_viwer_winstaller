using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace RPMViewer.Services;
/// <summary>WebView2/HWND content must not be parented to the per-pixel main HWND.
/// Keep the same layout slot, with its own ordinary opaque owned window.</summary>
internal sealed class OpaqueViewerHost : Border,IDisposable
{
 readonly Window owner;readonly FrameworkElement body;readonly KeyEventHandler keys;readonly DragEventHandler drop,over;
 Window? surface;bool disposed,placing,ownerClosing;
 public OpaqueViewerHost(Window owner,FrameworkElement body,KeyEventHandler keys,DragEventHandler drop,DragEventHandler over)
 {
  this.owner=owner;this.body=body;this.keys=keys;this.drop=drop;this.over=over;Background=Brushes.Black;
  Loaded+=LoadedHost;Unloaded+=(_,_)=>Dispose();SizeChanged+=Changed;
  owner.Closing+=OwnerClosing;owner.LocationChanged+=Moved;owner.StateChanged+=Moved;owner.IsVisibleChanged+=Visible;owner.LayoutUpdated+=Layout;
 }
 void LoadedHost(object sender,RoutedEventArgs e)
 {
  if(disposed||surface!=null)return;
  surface=new Window{Owner=owner,Content=body,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
   AllowsTransparency=false,Background=Brushes.Black,ShowInTaskbar=false,ShowActivated=false,Width=1,Height=1,Title="RPM Viewer · Arquivo"};
  surface.PreviewKeyDown+=keys;surface.AllowDrop=true;surface.PreviewDrop+=drop;surface.PreviewDragOver+=over;
  surface.Closing+=(_,a)=>{if(!disposed&&!ownerClosing){a.Cancel=true;owner.Dispatcher.BeginInvoke(new Action(()=>owner.Close()));}};
  surface.Closed+=(_,_)=>surface=null;
  Place();
 }
 void OwnerClosing(object? sender,CancelEventArgs e)=>ownerClosing=!e.Cancel;
 void Changed(object sender,SizeChangedEventArgs e)=>Place();
 void Moved(object? sender,EventArgs e)=>Place();
 void Visible(object sender,DependencyPropertyChangedEventArgs e)=>Place();
 void Layout(object? sender,EventArgs e)=>Place();
 void Place()
 {
  if(disposed||surface==null||placing)return;placing=true;
  try
  {
   if(!IsVisible||!owner.IsVisible||owner.WindowState==WindowState.Minimized||ActualWidth<=0||ActualHeight<=0||PresentationSource.FromVisual(this) is not {} source){surface.Hide();return;}
   var point=source.CompositionTarget.TransformFromDevice.Transform(PointToScreen(new Point()));
   if(double.IsNaN(surface.Left)||Math.Abs(surface.Left-point.X)>.1)surface.Left=point.X;
   if(double.IsNaN(surface.Top)||Math.Abs(surface.Top-point.Y)>.1)surface.Top=point.Y;
   if(Math.Abs(surface.Width-ActualWidth)>.1)surface.Width=ActualWidth;
   if(Math.Abs(surface.Height-ActualHeight)>.1)surface.Height=ActualHeight;
   if(!surface.IsVisible)surface.Show();
  }
  finally{placing=false;}
 }
 public void Dispose()
 {
  if(disposed)return;disposed=true;
  owner.Closing-=OwnerClosing;owner.LocationChanged-=Moved;owner.StateChanged-=Moved;owner.IsVisibleChanged-=Visible;owner.LayoutUpdated-=Layout;
  if(surface!=null){surface.PreviewKeyDown-=keys;surface.PreviewDrop-=drop;surface.PreviewDragOver-=over;surface.Content=null;surface.Close();surface=null;}
 }
}
