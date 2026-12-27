using System.Numerics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Windows.UI.Composition;
using Windows.UI.Composition.Desktop;

namespace RPMViewer.Services;

/// <summary>Windows 11 host backdrop, without Acrylic's added blur/tint graph.
/// The compositor owns the backdrop pixels; this class never captures the screen.</summary>
internal sealed class HostBackdropSurface : IDisposable
{
 [StructLayout(LayoutKind.Sequential)] struct QueueOptions { public int Size,ThreadType,ApartmentType; }
 [DllImport("CoreMessaging.dll")] static extern int CreateDispatcherQueueController(QueueOptions options,out nint controller);
 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(nint hwnd,int attribute,ref int value,int size);
 [ThreadStatic] static Windows.System.DispatcherQueueController? queue;
 readonly Window window;
 Compositor? compositor;
 DesktopWindowTarget? target;
 CompositionBackdropBrush? brush;
 Windows.UI.Composition.ContainerVisual? root;
 SpriteVisual? visual,tintVisual;
 CompositionColorBrush? tint;
 bool disposed;
 public HostBackdropSurface(Window window)
 {
  this.window=window;
  try
  {
   if(!OperatingSystem.IsWindowsVersionAtLeast(10,0,22000))throw new NotSupportedException("Host backdrop requer Windows 11.");
   if(Windows.System.DispatcherQueue.GetForCurrentThread()==null)
   {
    Marshal.ThrowExceptionForHR(CreateDispatcherQueueController(new QueueOptions{Size=12,ThreadType=2,ApartmentType=2},out var rawQueue));
    try{queue=WinRT.MarshalInspectable<Windows.System.DispatcherQueueController>.FromAbi(rawQueue);}
    finally{Marshal.Release(rawQueue);}
   }
   var handle=new WindowInteropHelper(window).Handle;
   int enabled=1;Marshal.ThrowExceptionForHR(DwmSetWindowAttribute(handle,17,ref enabled,sizeof(int))); // DWMWA_USE_HOSTBACKDROPBRUSH
   compositor=new Compositor();
   target=CreateTarget(compositor,handle);
   brush=compositor.CreateHostBackdropBrush();
   visual=compositor.CreateSpriteVisual();visual.Brush=brush;
   // Bottommost composition target: native WebView2/video children remain above the material.
   root=compositor.CreateContainerVisual();
   root.Children.InsertAtBottom(visual);
   tint=compositor.CreateColorBrush(Windows.UI.Color.FromArgb(5,12,14,16));
   tintVisual=compositor.CreateSpriteVisual();tintVisual.Brush=tint;root.Children.InsertAtTop(tintVisual);
   target.Root=root;
   window.SizeChanged+=Changed;window.DpiChanged+=DpiChanged;
   UpdateBounds();
  }
  catch{Dispose();throw;}
 }
 static unsafe DesktopWindowTarget CreateTarget(Compositor compositor,nint handle)
 {
  var raw=WinRT.MarshalInspectable<Compositor>.FromManaged(compositor);nint interop=0,target=0;
  try
  {
   var iid=new Guid("29E691FA-4567-4DCA-B319-D0F207EB6807");
   Marshal.ThrowExceptionForHR(Marshal.QueryInterface(raw,ref iid,out interop));
   var create=(delegate* unmanaged[Stdcall]<nint,nint,int,nint*,int>)(*(nint**)interop)[3];
   Marshal.ThrowExceptionForHR(create(interop,handle,0,&target));
   return WinRT.MarshalInspectable<DesktopWindowTarget>.FromAbi(target);
  }
  finally{if(target!=0)Marshal.Release(target);if(interop!=0)Marshal.Release(interop);Marshal.Release(raw);}
 }
 void Changed(object sender,SizeChangedEventArgs e)=>UpdateBounds();
 void DpiChanged(object sender,DpiChangedEventArgs e)=>UpdateBounds();
 public void SetTint(double opacity)
 {if(tint!=null)tint.Color=Windows.UI.Color.FromArgb((byte)Math.Round(Math.Clamp(opacity,0,1)*255),12,14,16);}
 public void UpdateBounds()
 {
  if(disposed||visual==null)return;
  var dpi=VisualTreeHelper.GetDpi(window);
  // This is a background surface, not an overlay on the source media.
  visual.Size=new Vector2((float)Math.Max(0,window.ActualWidth*dpi.DpiScaleX),(float)Math.Max(0,window.ActualHeight*dpi.DpiScaleY));
  if(root!=null)root.Size=visual.Size;if(tintVisual!=null)tintVisual.Size=visual.Size;
 }
 public void Dispose()
 {
  if(disposed)return;disposed=true;
  window.SizeChanged-=Changed;window.DpiChanged-=DpiChanged;
  try{if(target!=null)target.Root=null;}catch(Exception ex){AppLog.Write("Liberando fundo do compositor.",ex);}
  tintVisual?.Dispose();visual?.Dispose();root?.Dispose();tint?.Dispose();brush?.Dispose();target?.Dispose();compositor?.Dispose();
  visual=null;brush=null;target=null;compositor=null;
  var handle=new WindowInteropHelper(window).Handle;
  if(handle!=0){int disabled=0;DwmSetWindowAttribute(handle,17,ref disabled,sizeof(int));}
 }
}
