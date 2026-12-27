using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using RPMViewer.Services;
namespace RPMViewer.Viewers;

// Draw directly into the viewport: no oversized Image layout slot can crop before scaling.
public sealed class ImageViewer : UserControl, IDisposable
{
 sealed class Surface : FrameworkElement
 {
  public string? Error;public DecodedImage? Image;public double Zoom=1,Angle,X,Y;
  protected override Size MeasureOverride(Size available)=>new(double.IsInfinity(available.Width)?0:available.Width,double.IsInfinity(available.Height)?0:available.Height);
  protected override void OnRender(DrawingContext dc)
  {
   dc.DrawRectangle(Brushes.Transparent,null,new Rect(RenderSize));
   if(Image==null)
   {
    if(Error!=null)
    {
     var text=new FormattedText(Error,System.Globalization.CultureInfo.CurrentCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),14,UiColors.GreenBrush,VisualTreeHelper.GetDpi(this).PixelsPerDip){MaxTextWidth=Math.Max(1,Math.Min(620,ActualWidth-40))};
     dc.DrawText(text,new Point(Math.Max(20,(ActualWidth-text.Width)/2),Math.Max(20,(ActualHeight-text.Height)/2)));
    }
    return;
   }
   dc.PushClip(new RectangleGeometry(new Rect(RenderSize)));
   dc.PushTransform(new TranslateTransform(RenderSize.Width/2+X,RenderSize.Height/2+Y));
   dc.PushTransform(new RotateTransform(Angle));dc.PushTransform(new ScaleTransform(Zoom,Zoom));
   var frame=new Rect(-Image.Width/2d,-Image.Height/2d,Image.Width,Image.Height);dc.DrawImage(Image.Bitmap,frame);
   dc.Pop();dc.Pop();dc.Pop();dc.Pop();
  }
 }
 MediaFloatingPanel? imagePanel;Window? owner;
 readonly Surface surface=new();readonly string path;readonly CancellationToken token;
 readonly CancellationTokenSource animationCancel=new();Task? animation;
 bool disposed,dragging,upgrading,animatedWebp;string mode="fit";Point origin;double startX,startY;
 public event Action<int,int,int>? ImageStateChanged;public event Action? Ready;
 public ImageViewer(string file,CancellationToken cancellation)
 {
  path=file;token=cancellation;Background=Brushes.Transparent;HorizontalContentAlignment=HorizontalAlignment.Stretch;VerticalContentAlignment=VerticalAlignment.Stretch;Content=surface;Focusable=true;Loaded+=Load;
  LayoutUpdated+=PositionPanel;Unloaded+=(_,_)=>StopPanel();
  surface.SizeChanged+=(_,_)=>{if(mode!="manual")Fit(mode=="fill");else Draw();};
  surface.PreviewMouseWheel+=Wheel;PreviewMouseWheel+=Wheel;
  surface.MouseLeftButtonDown+=(_,e)=>{if(surface.Image==null)return;Focus();dragging=true;origin=e.GetPosition(surface);startX=surface.X;startY=surface.Y;surface.CaptureMouse();surface.Cursor=Cursors.SizeAll;e.Handled=true;};
  surface.MouseMove+=(_,e)=>{if(!dragging)return;var p=e.GetPosition(surface);surface.X=startX+p.X-origin.X;surface.Y=startY+p.Y-origin.Y;Draw();};
  surface.MouseLeftButtonUp+=(_,_)=>surface.ReleaseMouseCapture();surface.LostMouseCapture+=(_,_)=>{dragging=false;surface.Cursor=Cursors.Arrow;};
 }
 async void Load(object sender,RoutedEventArgs e)
 {
  Loaded-=Load;StartPanel();
  try
  {
   if(System.IO.Path.GetExtension(path).Equals(".webp",StringComparison.OrdinalIgnoreCase))
   {animation=PlayWebpAsync();await animation;return;}
   var dpi=VisualTreeHelper.GetDpi(this);int edge=Math.Max(ActualWidth*dpi.DpiScaleX,ActualHeight*dpi.DpiScaleY)>2048?4096:2048;
   var bitmap=await ImageMemoryCache.GetAsync(path,edge,token);if(disposed||token.IsCancellationRequested)return;
   surface.Image=bitmap;Fit(false);Ready?.Invoke();
  }
  catch(OperationCanceledException){}
  catch(Exception ex)when(ex is not OutOfMemoryException){if(!disposed){surface.Error="Não foi possível abrir a imagem.\n"+ex.Message;surface.InvalidateVisual();}AppLog.Write("Falha ao decodificar imagem.",ex);}
 }
 void Wheel(object sender,MouseWheelEventArgs e)
 {
  if(surface.Image==null)return;e.Handled=true;mode="manual";
  var p=e.GetPosition(surface);
  (surface.Zoom,surface.X,surface.Y)=MediaZoomGeometry.At(surface.Zoom,surface.X,surface.Y,p.X-surface.ActualWidth/2,p.Y-surface.ActualHeight/2,e.Delta);Draw();_=EnsureDetailAsync();
 }
 void StartPanel()
 {
  if(disposed||imagePanel!=null)return;owner=Window.GetWindow(this);if(owner==null)return;
  Content=null;
  imagePanel=new MediaFloatingPanel(owner,surface,keys:(sender,e)=>{if(owner is MainWindow main)main.MediaKeys(sender,e);},clear:true,behindOverlays:true);
  owner.LocationChanged+=PositionPanel;owner.StateChanged+=PositionPanel;PositionPanel(null,EventArgs.Empty);
 }
 void PositionPanel(object? sender,EventArgs e)
 {
  if(imagePanel==null)return;
  if(disposed||!IsLoaded||!IsVisible||ActualWidth<=0||ActualHeight<=0){imagePanel.Hide();return;}
  imagePanel.Place(this,0,0,ActualWidth,ActualHeight);
 }
 void StopPanel()
 {
  if(owner!=null){owner.LocationChanged-=PositionPanel;owner.StateChanged-=PositionPanel;owner=null;}
  imagePanel?.Dispose();imagePanel=null;
 }
 async Task PlayWebpAsync()
 {
  using var linked=CancellationTokenSource.CreateLinkedTokenSource(token,animationCancel.Token);var cancellation=linked.Token;
  await Task.Run(async()=>
  {
   // One frame at a time: animated files never expand into a collection of bitmaps.
   using var decoder=new WebpDecoder(path,2048);bool first=true;int loops=0;
   do
   {
    for(int i=0;i<decoder.FrameCount;i++)
    {
     var frame=decoder.ReadFrame(i,cancellation);
     var bitmap=System.Windows.Media.Imaging.BitmapSource.Create(frame.PixelWidth,frame.PixelHeight,96,96,PixelFormats.Pbgra32,null,frame.Pixels,frame.PixelWidth*4);bitmap.Freeze();
     await Dispatcher.InvokeAsync(()=>
     {
      if(disposed)return;animatedWebp=decoder.FrameCount>1;surface.Image=new(bitmap,frame.Width,frame.Height,frame.PixelWidth==frame.Width&&frame.PixelHeight==frame.Height);
      if(first){first=false;Fit(false);Ready?.Invoke();}else Draw();
     },System.Windows.Threading.DispatcherPriority.Render,cancellation).Task;
     if(decoder.FrameCount>1)await Task.Delay(frame.Duration,cancellation);
    }
    loops++;
   }while(decoder.FrameCount>1&&(decoder.Repetitions<0||loops<=decoder.Repetitions));
  },cancellation);
 }
 void Draw(){surface.InvalidateVisual();if(surface.Image is {} image)ImageStateChanged?.Invoke(image.Width,image.Height,(int)Math.Round(surface.Zoom*100));}
 void Fit(bool fill)
 {
  mode=fill?"fill":"fit";if(surface.Image is not {} image||surface.ActualWidth<=0||surface.ActualHeight<=0)return;
  surface.Zoom=ImageGeometry.FitScale(image.Width,image.Height,surface.ActualWidth,surface.ActualHeight,(int)surface.Angle,fill);surface.X=0;surface.Y=fill?0:ImageGeometry.TopOffset(ImageGeometry.RotatedSize(image.Width,image.Height,(int)surface.Angle).Height,surface.Zoom,surface.ActualHeight);Draw();
 }
 async Task EnsureDetailAsync(bool force=false)
 {
  if(disposed||upgrading||animatedWebp||surface.Image is not {} image||image.FullResolution)return;
  var dpi=VisualTreeHelper.GetDpi(this);
  if(!force&&surface.Zoom*Math.Max(dpi.DpiScaleX,dpi.DpiScaleY)<=((double)image.Bitmap.PixelWidth/image.Width)*1.15)return;
  upgrading=true;
  try{var full=await ImageMemoryCache.GetAsync(path,0,token);if(!disposed&&!token.IsCancellationRequested){surface.Image=full;Draw();}}
  catch(OperationCanceledException){}
  catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("Não foi possível ampliar a resolução; mantendo prévia.",ex);}
  finally{upgrading=false;}
 }
 public Task CommandAsync(string command)
 {
  if(disposed||surface.Image==null)return Task.CompletedTask;
  switch(command)
  {
   case "fit":surface.ReleaseMouseCapture();dragging=false;Fit(false);break;case "fill":Fit(true);break;case "original":SetZoom(100);break;
   case "rotate":surface.Angle=(surface.Angle+90)%360;Fit(false);break;
   case "rotateleft":surface.Angle=(surface.Angle+270)%360;Fit(false);break;
   case "in":mode="manual";surface.Zoom=Math.Clamp(surface.Zoom*1.1,.01,30);Draw();_=EnsureDetailAsync();break;
   case "out":mode="manual";surface.Zoom=Math.Clamp(surface.Zoom/1.1,.01,30);Draw();break;
  }
  return Task.CompletedTask;
 }
 public void SetZoom(int percent){if(disposed||surface.Image==null)return;mode="manual";surface.Zoom=Math.Clamp(percent,1,3000)/100d;surface.X=surface.Y=0;Draw();_=EnsureDetailAsync();}
 public async Task PrintAsync()
 {
  if(disposed||surface.Image==null)return;await EnsureDetailAsync(true);if(disposed||surface.Image==null)return;
  var dialog=new PrintDialog();if(dialog.ShowDialog()==true)
  {var sheet=new Image{Source=surface.Image.Bitmap,Stretch=Stretch.Uniform,Width=dialog.PrintableAreaWidth,Height=dialog.PrintableAreaHeight};sheet.Measure(new Size(sheet.Width,sheet.Height));sheet.Arrange(new Rect(0,0,sheet.Width,sheet.Height));dialog.PrintVisual(sheet,System.IO.Path.GetFileName(path));}
 }
 public void Dispose(){disposed=true;StopPanel();animationCancel.Cancel();if(animation==null)animationCancel.Dispose();else _=animation.ContinueWith(_=>animationCancel.Dispose(),TaskScheduler.Default);surface.ReleaseMouseCapture();surface.Image=null;surface.InvalidateVisual();}
}
