using LibVLCSharp.Shared.Structures;
using System.Windows.Input;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using LibVLCSharp.Shared;
using Microsoft.Win32;
using RPMViewer.Services;
using System.IO;
using System.Windows.Media.Imaging;
namespace RPMViewer.Viewers;
public sealed partial class VideoViewer : UserControl, IDisposable
{
 readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromMilliseconds(125)};
 readonly DispatcherTimer brightnessTimer=new(){Interval=TimeSpan.FromMilliseconds(40)};
 readonly DispatcherTimer preferencesTimer=new(){Interval=TimeSpan.FromMilliseconds(750)};
 readonly SemaphoreSlim lifetime=new(1,1);
 readonly LibraryStore store;readonly string path;readonly CancellationToken token;
 readonly bool audioOnly,network;readonly DateTime opening=DateTime.UtcNow;bool playedOnce;volatile bool failed;
 readonly CancellationTokenSource artworkCancel=new();Task? artworkTask;
 LibVLC? engine;LibVLCSharp.Shared.MediaPlayer? player;
 volatile bool disposed;
 bool audioStarted;long restartAt=-1;bool pauseAfterRestart;
 bool moving,loop=true,restored,started,updating,finished,restarting,ratePending=true;int tick;long last;
 uint videoWidth,videoHeight;double videoScale=1,offsetX,offsetY;bool manualZoom,panning;Point panOrigin;double panX,panY;
 readonly object inputGate=new();readonly List<VideoWheelInput.Input> pendingInput=new();
 bool renderingAttached;TimeSpan lastRenderingTime=TimeSpan.MinValue;
 VideoWheelInput? wheelInput;NativeVideoPlane? plane;bool warnedDimensions;
 readonly VideoZoomMotion zoom=new();
 bool zoomAnimating=>zoom.Active;
 readonly System.Diagnostics.Stopwatch zoomClock=new();
 Window? hostWindow,controlsOwner;
 MediaFloatingPanel? videoPanel;
 MediaFloatingPanel? controlsPanel,previousPanel,nextPanel,statusPanel;
 string lastMediaDetails="";
 public event Action<string>? MediaDetailsChanged;
 static readonly Geometry PlayShape=Geometry.Parse("M5 3L13 8L5 13Z"),PauseShape=Geometry.Parse("M5 3V13 M11 3V13"),MutedShape=Geometry.Parse("M2 6H5L9 2V14L5 10H2Z M12 6L16 10 M16 6L12 10"),SoundShape=Geometry.Parse("M2 6H5L9 2V14L5 10H2Z M12 5Q16 8 12 11");
 public event Action? FullscreenRequested;
 public event Action<int>? NavigateMedia;
 public event Action? ReconnectRequested;
 public VideoViewer(string file,LibraryStore library,CancellationToken cancellation=default,bool internet=false)
 {
  path=file;store=library;token=cancellation;network=internet;audioOnly=FileKinds.Kind(network?new Uri(file).AbsolutePath:file)=="Áudios";store.RefreshAudioPreferences();InitializeComponent();
  if(audioOnly){AudioLabel.Visibility=Visibility.Visible;Surface.Visibility=Visibility.Collapsed;}
  PreviousMediaButton.Visibility=NextMediaButton.Visibility=network?Visibility.Collapsed:Visibility.Visible;
  loop=store.Settings.VideoLoop;VolumeSlider.Value=PlaybackControls.StartVolume(store.Settings.VideoVolumePercent??PlaybackControls.LegacyVolume(store.Settings.VideoVolume),store.Settings.LastAudibleVolumePercent);
  store.Settings.VideoMuted=false;store.Settings.VideoVolumePercent=VolumeSlider.Value;store.Settings.LastAudibleVolumePercent=VolumeSlider.Value;
  BrightnessSlider.Value=store.Settings.VideoBrightnessPercent;
  if(audioOnly){BrightnessButton.Visibility=BrightnessControl.Visibility=Visibility.Collapsed;BrightnessIconColumn.Width=BrightnessValueColumn.Width=new GridLength(0);}
  UpdateBrightnessLabel();
  brightnessTimer.Tick+=(_,_)=>{brightnessTimer.Stop();ApplyBrightness();};
  BrightnessSlider.ValueChanged+=(_,_)=>
  {
   if(disposed)return;
   store.Settings.VideoBrightnessPercent=PlaybackControls.Brightness(BrightnessSlider.Value);
   UpdateBrightnessLabel();QueuePreferences();
   if(!brightnessTimer.IsEnabled)brightnessTimer.Start();
  };
  UpdateVolumeLabel();
  preferencesTimer.Tick+=(_,_)=>{preferencesTimer.Stop();store.Save();};
  SeekSlider.AddHandler(Thumb.DragStartedEvent,new DragStartedEventHandler((_,_)=>moving=true));
  SeekSlider.AddHandler(Thumb.DragCompletedEvent,new DragCompletedEventHandler((_,_)=>{moving=false;ApplySeek();}));
  SeekSlider.ValueChanged+=(_,_)=>{if(!updating&&!moving)ApplySeek();};
  VolumeSlider.AddHandler(Thumb.DragCompletedEvent,new DragCompletedEventHandler((_,_)=>FlushPreferences()));
  VolumeSlider.PreviewMouseLeftButtonUp+=(_,_)=>FlushPreferences();
  VolumeSlider.PreviewKeyUp+=(_,_)=>FlushPreferences();
  VolumeSlider.ValueChanged+=(_,_)=>{if(disposed)return;store.Settings.VideoVolumePercent=PlaybackControls.Volume(VolumeSlider.Value);if(VolumeSlider.Value>0)store.Settings.LastAudibleVolumePercent=VolumeSlider.Value;store.Settings.VideoVolume=Math.Sqrt(Math.Min(VolumeSlider.Value,100)/100)*100;ApplyVolume();UpdateVolumeLabel();QueuePreferences();};
  VideoViewport.SizeChanged+=(_,_)=>{zoom.Stop();FitVideo();};
  Loaded+=Load;Loaded+=(_,_)=>{StartWheelInput();StartControlsPanel();};timer.Tick+=Tick;
  VideoViewport.LayoutUpdated+=UpdateWheelRegion;
  VideoLayout.LayoutUpdated+=PositionControlsPanel;
  Surface.LayoutUpdated+=(_,_)=>PlaceNativeVideo();
  Unloaded+=(_,_)=>{StopWheelInput();StopControlsPanel();};
 }
 async void Load(object sender,RoutedEventArgs e)
 {
  Loaded-=Load;if(started||disposed)return;started=true;
  StartWheelInput();
  try
  {
   PlaybackStatus.Text=FileKinds.Kind(path)=="Áudios"?"Preparando áudio…":"Preparando vídeo…";
   engine=await VideoEngine.GetAsync().WaitAsync(token);if(disposed)return;
   await lifetime.WaitAsync(token);
   try
   {
    if(disposed)return;
    player=await Task.Run(()=>new LibVLCSharp.Shared.MediaPlayer(engine),token);
    if(disposed){player.Dispose();player=null;return;}
    if(!audioOnly){StartVideoPanel();Surface.UpdateLayout();plane=new NativeVideoPlane(Surface.Handle);player.Hwnd=plane.Handle;player.Scale=0;player.CropGeometry="";}
    ApplyVolume();player.Mute=false;
    player.EnableKeyInput=false;player.EnableMouseInput=false;
    player.Vout+=VideoOutputChanged;player.Playing+=PlaybackStarted;player.Buffering+=Buffering;player.EncounteredError+=PlaybackError;player.EndReached+=PlaybackEnded;
    using var media=new Media(engine,new Uri(path));ConfigureMedia(media);var active=player;
    var played=await Task.Run(()=>active.Play(media),token);
    if(disposed)return;
    if(!played||failed)throw new InvalidOperationException("O mecanismo não conseguiu iniciar o vídeo.");
    timer.Start();VideoTools.IsEnabled=true;
    if(!network)PlaybackStatus.Visibility=Visibility.Collapsed;
    if(audioOnly&&!network)artworkTask=LoadArtworkAsync();
   }
   finally{lifetime.Release();}
  }
  catch(OperationCanceledException){if(!disposed)PlaybackStatus.Text="Abertura cancelada.";}
  catch(Exception ex){if(!network)AppLog.Write("Falha ao iniciar mídia local.",ex);else AppLog.Write("Falha ao iniciar transmissão de Internet.");if(!disposed){PlaybackStatus.Text="Não foi possível abrir o arquivo de mídia.\n"+ex.Message;PlaybackStatus.Visibility=Visibility.Visible;}}
 }
 void ConfigureMedia(Media media)
 {
  media.AddOption(":input-repeat="+PlaybackControls.RepeatCount(loop,network));
  media.AddOption(network?":network-caching=1200":":file-caching=50");
  if(!network)media.AddOption(":sub-autodetect-file=0"); // Avoid enumerating large folders before playback. Manual SRT remains available.
  if(network){media.AddOption(":http-reconnect");media.AddOption(":http-connect-timeout=10000");}
 }
 void PlaybackStarted(object? sender,EventArgs e)
 {
  if(disposed||Dispatcher.HasShutdownStarted)return;
  Dispatcher.BeginInvoke(new Action(()=>{if(disposed)return;playedOnce=true;ApplyVolume();if(!audioStarted){audioStarted=true;player!.Mute=false;}if(restartAt>=0){var at=restartAt;restartAt=-1;player!.Time=at;if(pauseAfterRestart)player.SetPause(true);}ApplyBrightness();FitVideo();PlaybackStatus.Visibility=Visibility.Collapsed;}));
 }
 void VideoOutputChanged(object? sender,MediaPlayerVoutEventArgs e)
 {
  if(e.Count==0||disposed||Dispatcher.HasShutdownStarted)return;
  Dispatcher.BeginInvoke(new Action(()=>{if(!disposed)ApplyBrightness();}));
 }
 void ApplyBrightness()
 {
  if(player==null||disposed||audioOnly)return;
  float factor=(float)(PlaybackControls.Brightness(BrightnessSlider.Value)/100);
  // Apply to decoded video, never to the desktop, glass backdrop or source file.
  player.SetAdjustInt(VideoAdjustOption.Enable,factor==1?0:1);
  if(factor!=1)player.SetAdjustFloat(VideoAdjustOption.Brightness,factor);
 }
 void UpdateBrightnessLabel()=>BrightnessSlider.ToolTip=$"Brilho: {BrightnessSlider.Value:0.0}% de 200% · padrão: 100% · roda/setas: 0,1% · Shift+roda: 1%";
 void ResetBrightness(object sender,RoutedEventArgs e)
 {
  BrightnessSlider.Value=100;brightnessTimer.Stop();ApplyBrightness();
 }
 void BrightnessWheel(object sender,MouseWheelEventArgs e)
 {
  if(Keyboard.Modifiers.HasFlag(ModifierKeys.Control))return;
  BrightnessSlider.Value=PlaybackControls.Brightness(BrightnessSlider.Value+e.Delta/120d*(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)?1:.1));e.Handled=true;
 }
 void Buffering(object? sender,MediaPlayerBufferingEventArgs e)
 {
  if(!network||failed||disposed||Dispatcher.HasShutdownStarted)return;
  var percent=e.Cache;Dispatcher.BeginInvoke(new Action(()=>{if(disposed)return;PlaybackStatus.Text="Carregando transmissão… "+Math.Clamp((int)percent,0,100)+"%";PlaybackStatus.Visibility=percent>=100?Visibility.Collapsed:Visibility.Visible;}));
 }
 async Task LoadArtworkAsync()
 {
  var cancellation=artworkCancel.Token;
  try
  {
   var bitmap=await Task.Run(async()=>
   {
    cancellation.ThrowIfCancellationRequested();
    try{var bytes=AlbumArtReader.Embedded(path,cancellation);if(bytes!=null&&DecodeCover(bytes) is {} embedded)return embedded;}catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or InvalidDataException){AppLog.Write("Capa incorporada indisponível.",ex);}
    if(engine!=null)
    {
     try{using var metadata=new Media(engine,new Uri(path));await metadata.Parse(MediaParseOptions.ParseLocal|MediaParseOptions.FetchLocal,5000,cancellation).ConfigureAwait(false);
     cancellation.ThrowIfCancellationRequested();var art=metadata.Meta(MetadataType.ArtworkURL);
     if(Uri.TryCreate(art,UriKind.Absolute,out var uri)&&uri.IsFile&&ReadCover(uri.LocalPath) is {} extracted)return extracted;}
     catch(OperationCanceledException){throw;}catch(Exception ex){AppLog.Write("Capa local do reprodutor indisponível.",ex);}
    }
    cancellation.ThrowIfCancellationRequested();var folder=AlbumArtReader.Folder(path);return folder==null?null:ReadCover(folder);
   },cancellation);
   if(disposed||cancellation.IsCancellationRequested)return;
   if(bitmap!=null){AudioCover.Source=bitmap;AudioCover.Visibility=Visibility.Visible;AudioLabel.Visibility=Visibility.Collapsed;}
   else AudioLabel.ToolTip="Este arquivo não contém uma capa compatível e nenhuma capa foi encontrada na pasta.";
  }
  catch(OperationCanceledException){}
  catch(Exception ex){AppLog.Write("Não foi possível ler a capa da música.",ex);}
 }
 static BitmapSource? ReadCover(string path)
 {
  try{return File.Exists(path)&&new FileInfo(path).Length<=AlbumArtReader.Limit?DecodeCover(File.ReadAllBytes(path)):null;}
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){return null;}
 }
 static BitmapSource? DecodeCover(byte[] bytes)
 {
  try{using var input=new MemoryStream(bytes,false);var image=new BitmapImage();image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.DecodePixelWidth=1024;image.StreamSource=input;image.EndInit();image.Freeze();return image;}
  catch(Exception ex)when(ex is NotSupportedException or FileFormatException or ArgumentException or IOException){return null;}
 }
 void PlaybackError(object? sender,EventArgs e)
 {
  failed=true;
  if(disposed||Dispatcher.HasShutdownStarted)return;
  Dispatcher.BeginInvoke(new Action(()=>{if(disposed)return;if(network){timer.Stop();VideoTools.IsEnabled=true;PlayButton.IsEnabled=false;SeekSlider.IsEnabled=false;}PlaybackStatus.Text=network?"Não foi possível reproduzir o link. Use um endereço direto de vídeo/áudio ou de transmissão. Páginas, login, DRM e bloqueios do servidor podem impedir a reprodução. Use ⋯ → Reabrir transmissão para tentar novamente.":"Não foi possível reproduzir este vídeo. O arquivo pode estar inválido, protegido por DRM ou usar um codec indisponível.";PlaybackStatus.Visibility=Visibility.Visible;}));
 }
 void PlaybackEnded(object? sender,EventArgs e)
 {
  if(disposed||Dispatcher.HasShutdownStarted)return;
  Dispatcher.BeginInvoke(new Action(async()=>
  {
  if(disposed)return;finished=true;last=0;UpdatePlayIcon(false);
  if(loop&&!failed)try{await RestartAsync();}catch(Exception ex){if(!disposed){PlaybackStatus.Text=ex.Message;PlaybackStatus.Visibility=Visibility.Visible;}}
  }));
 }
 async Task RestartAsync(long resumeAt=-1,bool paused=false)
 {
  if(disposed||player==null||engine==null||restarting)return;restarting=true;
  await lifetime.WaitAsync();
  try
  {
   if(disposed||player==null)return;restartAt=resumeAt;pauseAfterRestart=paused;var active=player;
   var played=await Task.Run(()=>{active.Stop();using var media=new Media(engine,new Uri(path));ConfigureMedia(media);return active.Play(media);});
   if(!played)throw new InvalidOperationException("Não foi possível reiniciar o vídeo.");
   if(!disposed){finished=false;ratePending=true;}
  }
  finally{restarting=false;lifetime.Release();}
 }
 void Tick(object? sender,EventArgs e)
 {
  if(disposed||player==null)return;
  if(network&&!playedOnce&&DateTime.UtcNow-opening>TimeSpan.FromSeconds(35))
  {
   failed=true;VideoTools.IsEnabled=true;PlayButton.IsEnabled=false;SeekSlider.IsEnabled=false;timer.Stop();PlaybackStatus.Text="O servidor não iniciou a reprodução. Verifique a conexão e se o link aponta para a mídia. Use ⋯ → Reabrir transmissão. Vídeos com login/DRM podem não funcionar.";PlaybackStatus.Visibility=Visibility.Visible;var active=player;_=Task.Run(()=>{try{active.Stop();}catch{}});return;
  }
  if(!audioOnly&&(videoWidth==0||tick%16==0))RefreshVideoDimensions();
  string details=(videoWidth>0?$"{videoWidth} × {videoHeight}":"")+(player.Length>0?$" · {FormatTime(player.Length)}":"");
  if(details!=lastMediaDetails){lastMediaDetails=details;MediaDetailsChanged?.Invoke(details.Trim(' ','·'));}
  if(ratePending&&player.IsPlaying){ratePending=false;player.SetRate((float)store.Settings.VideoRate);}
  long length=Math.Max(0,player.Length),position=Math.Max(0,player.Time);
  if(!moving&&!SeekSlider.IsMouseCaptureWithin){updating=true;SeekSlider.Value=Math.Clamp(player.Position,0,1);updating=false;}
  SeekSlider.IsEnabled=player.IsSeekable&&length>0;
  if(!finished)last=position;
  ElapsedText.Text=FormatTime(moving?(long)(SeekSlider.Value*length):position);DurationText.Text=network&&length<=0?"AO VIVO":FormatTime(length);
  SeekSlider.ToolTip=$"{FormatTime((long)(SeekSlider.Value*length))} / {FormatTime(length)}";
  UpdatePlayIcon(player.IsPlaying);MuteButton.ToolTip=player.Mute?"Ativar áudio":"Silenciar";
  MuteGlyph.Data=player.Mute?MutedShape:SoundShape;
  if(!network&&!restored&&length>0&&player.IsSeekable){restored=true;if(store.Settings.Positions.TryGetValue(path,out var pos)&&pos>0&&pos<length-3000)player.Time=pos;}
  if(++tick%80==0)SavePosition();
 }
 static string FormatTime(long value){var t=TimeSpan.FromMilliseconds(Math.Max(0,value));return t.TotalHours>=1?$"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}":$"{t.Minutes:00}:{t.Seconds:00}";}
 void RefreshVideoDimensions()
 {
  if(player==null)return;uint width=0,height=0;player.Size(0,ref width,ref height);if(width==0||height==0)return;
  uint sarNum=1,sarDen=1;int orientation=0;
  try
  {
   using var media=player.Media;
   var tracks=media?.Tracks?.Where(t=>t.TrackType==TrackType.Video).ToArray();
   if(tracks is {Length:>0}){var track=tracks.FirstOrDefault(t=>t.Id==player.VideoTrack);if(track.TrackType!=TrackType.Video)track=tracks[0];var info=track.Data.Video;sarNum=info.SarNum;sarDen=info.SarDen;orientation=(int)info.Orientation;}
  }
  catch(Exception ex){if(!warnedDimensions){warnedDimensions=true;AppLog.Write("Orientação do vídeo indisponível; usando dimensões da faixa.",ex);}}
  var size=MediaZoomGeometry.DisplaySize(width,height,sarNum,sarDen,orientation);
  if(videoWidth!=size.Width||videoHeight!=size.Height){videoWidth=size.Width;videoHeight=size.Height;FitVideo();}
 }
 void FitVideo()
 {
  if(videoWidth==0||videoHeight==0||VideoViewport.ActualWidth<=0||VideoViewport.ActualHeight<=0)return;
  if(!manualZoom)videoScale=ImageGeometry.FitScale(videoWidth,videoHeight,VideoViewport.ActualWidth,VideoViewport.ActualHeight,0);
  var dpi=VisualTreeHelper.GetDpi(Surface);
  double before=videoScale;videoScale=Math.Min(videoScale,MediaZoomGeometry.MaximumVideoScale(videoWidth,videoHeight,dpi.DpiScaleX,dpi.DpiScaleY));
  if(before!=videoScale){offsetX*=videoScale/before;offsetY*=videoScale/before;}
  if(!manualZoom){offsetX=0;offsetY=ImageGeometry.TopOffset(videoHeight,videoScale,VideoViewport.ActualHeight);}
  var view=MediaZoomGeometry.Visible(videoWidth,videoHeight,VideoViewport.ActualWidth,VideoViewport.ActualHeight,videoScale,offsetX,offsetY);
  Surface.Visibility=view.Visible?Visibility.Visible:Visibility.Hidden;
  if(!view.Visible){videoPanel?.Hide();return;}
  Surface.Margin=new Thickness(0);Surface.Width=view.Width;Surface.Height=view.Height;
  videoPanel?.Place(VideoViewport,view.Left,view.Top,view.Width,view.Height);
  // Finish this host's layout synchronously, then place its full video child.
  Surface.UpdateLayout();
  PlaceNativeVideo();
  if(ZoomResetButton.Visibility==Visibility.Visible)ZoomText.Text=$"{videoScale:0%}";
 }

 void PlaceNativeVideo()
 {
  if(disposed||plane==null||videoWidth==0||!Surface.IsArrangeValid||Surface.Visibility!=Visibility.Visible)return;
  var dpi=VisualTreeHelper.GetDpi(Surface);
  if(videoScale>MediaZoomGeometry.MaximumVideoScale(videoWidth,videoHeight,dpi.DpiScaleX,dpi.DpiScaleY)+.000001){FitVideo();return;}
  var placement=MediaZoomGeometry.NativePlane(videoWidth,videoHeight,VideoViewport.ActualWidth,VideoViewport.ActualHeight,videoScale,offsetX,offsetY,dpi.DpiScaleX,dpi.DpiScaleY);
  plane.Place(placement.X,placement.Y,placement.Width,placement.Height);
 }
 void ApplyVolume()
 {
  if(player==null||disposed)return;
  var gain=PlaybackControls.AudioGain(VolumeSlider.Value);
  // Integer levels up to 100% need no filter at all. This avoids the built-in
  // equalizer attenuation; fractions and amplification use compensated preamp.
  if(VolumeSlider.Value<=100&&Math.Abs(VolumeSlider.Value-Math.Round(VolumeSlider.Value))<.00001)
   player.UnsetEqualizer();
  else
  {
   using var equalizer=new Equalizer();
   if(!equalizer.SetPreamp(gain.Preamp)||!player.SetEqualizer(equalizer))
    AppLog.Write("Não foi possível aplicar o ganho de áudio solicitado.");
  }
  player.Volume=gain.NativeVolume;
 }
 void UpdateVolumeLabel()=>VolumeSlider.ToolTip=$"Volume: {VolumeSlider.Value:0.0}% de 200% · roda/setas: 0,1% · Shift+roda: 1%"+(VolumeSlider.Value>100?" · Amplificação: pode distorcer áudio já alto.":"");
 public void AdjustVolume(double delta)=>VolumeSlider.Value=PlaybackControls.Volume(VolumeSlider.Value+delta);
 void VolumeWheel(object sender,MouseWheelEventArgs e)
 {
  if(Keyboard.Modifiers.HasFlag(ModifierKeys.Control))return;
  AdjustVolume(e.Delta/120d*(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)?1:.1));e.Handled=true;
 }
 void VideoWheel(object sender,MouseWheelEventArgs e)
 {
  if(audioOnly||disposed)return;
  var point=VideoViewport.PointFromScreen(((System.Windows.UIElement)sender).PointToScreen(e.GetPosition((System.Windows.IInputElement)sender)));
  ChangeZoom(e.Delta,point);e.Handled=true;
 }
 void ChangeZoom(int delta,Point? anchor=null)
 {
  if(disposed||audioOnly||videoWidth==0)return;
  var point=anchor??new Point(VideoViewport.ActualWidth/2,VideoViewport.ActualHeight/2);
  if(panning){zoom.Stop();panning=false;}
  if(!zoom.Active)zoomClock.Restart();
  var dpi=VisualTreeHelper.GetDpi(Surface);
  zoom.Wheel(videoScale,offsetX,offsetY,delta,point.X-VideoViewport.ActualWidth/2,point.Y-VideoViewport.ActualHeight/2,MediaZoomGeometry.MaximumVideoScale(videoWidth,videoHeight,dpi.DpiScaleX,dpi.DpiScaleY));
  manualZoom=true;
 }
 void ShowZoom()
 {
  ZoomText.Text=$"{videoScale:0%}";ZoomResetButton.Visibility=Visibility.Visible;
  MoreButton.ToolTip=$"Zoom: {videoScale:0%} · roda para ampliar · arraste para mover · Ctrl+0 para ajustar";
 }
 public void ResetZoom(){zoom.Stop();manualZoom=false;offsetX=offsetY=0;panning=false;FitVideo();ShowZoom();}
 void OriginalVideo(){zoom.Stop();manualZoom=true;videoScale=1;offsetX=offsetY=0;FitVideo();ShowZoom();}
 void FillVideo(){zoom.Stop();manualZoom=true;videoScale=ImageGeometry.FitScale(videoWidth,videoHeight,VideoViewport.ActualWidth,VideoViewport.ActualHeight,0,true);offsetX=offsetY=0;FitVideo();ShowZoom();}
 void ResetZoomClick(object sender,RoutedEventArgs e){ResetZoom();hostWindow?.Activate();hostWindow?.Focus();}
 void VideoOverlayKey(object sender,KeyEventArgs e)
 {
  if(Keyboard.Modifiers.HasFlag(ModifierKeys.Control)&&(e.Key is Key.D0 or Key.NumPad0)){ResetZoom();e.Handled=true;}
 }
 void StartWheelInput()
 {
  if(audioOnly||disposed||wheelInput!=null)return;
  hostWindow=Window.GetWindow(this);
  wheelInput=new VideoWheelInput(input=>
  {
   lock(inputGate)
   {
    if(pendingInput.Count>256){pendingInput.Clear();pendingInput.Add(new(4,0,0,0));}
    if(input.Kind==2&&pendingInput.Count>0&&pendingInput[^1].Kind==2)pendingInput[^1]=input;
    else pendingInput.Add(input);
   }
  });
  if(!renderingAttached){CompositionTarget.Rendering+=RenderInput;renderingAttached=true;lastRenderingTime=TimeSpan.MinValue;}
  if(hostWindow!=null){hostWindow.LocationChanged+=UpdateWheelRegion;hostWindow.StateChanged+=UpdateWheelRegion;}
  UpdateWheelRegion(null,EventArgs.Empty);
 }
 void StartVideoPanel()
 {
  if(videoPanel!=null||audioOnly)return;var owner=Window.GetWindow(this);if(owner==null)return;
  VideoViewport.Children.Remove(Surface);Surface.Margin=new Thickness(0);
  videoPanel=new MediaFloatingPanel(owner,Surface,keys:(sender,e)=>{if(owner is MainWindow main)main.MediaKeys(sender,e);},behindOverlays:true,opaque:true);
  videoPanel.Place(VideoViewport,0,0,Math.Max(1,Surface.Width),Math.Max(1,Surface.Height));
 }
 void PositionVideoPanel()
 {
  if(videoPanel==null||videoWidth==0||videoHeight==0)return;
  if(disposed||!IsVisible||!IsLoaded){videoPanel.Hide();return;}
  var view=MediaZoomGeometry.Visible(videoWidth,videoHeight,VideoViewport.ActualWidth,VideoViewport.ActualHeight,videoScale,offsetX,offsetY);
  if(view.Visible)videoPanel.Place(VideoViewport,view.Left,view.Top,view.Width,view.Height);else videoPanel.Hide();
 }
 void StartControlsPanel()
 {
  if(disposed||controlsPanel!=null)return;
  controlsOwner=Window.GetWindow(this);if(controlsOwner==null)return;
  if(ControlsSurface.Parent is Panel parent)parent.Children.Remove(ControlsSurface);
  VolumePercent.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("Value"){Source=VolumeSlider,StringFormat="{0:0.#}%"});
  BrightnessPercent.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("Value"){Source=BrightnessSlider,StringFormat="{0:0.#}%"});
  controlsPanel=new MediaFloatingPanel(controlsOwner,ControlsSurface,keys:(sender,e)=>{if(controlsOwner is MainWindow main)main.MediaKeys(sender,e);},clear:true);
  if(PreviousMediaButton.Parent is Panel previousParent)previousParent.Children.Remove(PreviousMediaButton);
  if(NextMediaButton.Parent is Panel nextParent)nextParent.Children.Remove(NextMediaButton);
  if(PlaybackStatus.Parent is Panel statusParent)statusParent.Children.Remove(PlaybackStatus);
  previousPanel=new MediaFloatingPanel(controlsOwner,PreviousMediaButton,clear:true);
  nextPanel=new MediaFloatingPanel(controlsOwner,NextMediaButton,clear:true);
  statusPanel=new MediaFloatingPanel(controlsOwner,PlaybackStatus,passive:true);
  ControlsSurface.Visibility=Visibility.Visible;
  controlsOwner.LocationChanged+=PositionControlsPanel;controlsOwner.StateChanged+=PositionControlsPanel;
  PositionControlsPanel(null,EventArgs.Empty);
 }
 void PositionControlsPanel(object? sender,EventArgs e)
 {
  PositionVideoPanel();
  if(controlsPanel==null)return;
  if(disposed||!IsLoaded||!IsVisible||VideoLayout.ActualWidth<=0||VideoLayout.ActualHeight<=0||controlsOwner?.WindowState==WindowState.Minimized){controlsPanel.Hide();previousPanel?.Hide();nextPanel?.Hide();statusPanel?.Hide();return;}
  var bounds=MediaOverlayLayout.Calculate(VideoLayout.ActualWidth,controlsOwner is MainWindow mainOwner?mainOwner.MediaOverlayHeight(VideoLayout.ActualWidth,VideoLayout.ActualHeight,true):VideoLayout.ActualHeight,audioOnly?520:600).Controls;
  controlsPanel.SetGlass(store.Settings.MediaGlass&&!StartupRecovery.SafeMode);
  controlsPanel.Place(VideoLayout,bounds.X,bounds.Y,bounds.Width,bounds.Height);
  double middle=Math.Max(0,(VideoLayout.ActualHeight-40)/2);
  previousPanel?.Place(VideoLayout,0,middle,42,40);
  nextPanel?.Place(VideoLayout,Math.Max(0,VideoLayout.ActualWidth-42),middle,42,40);
  if(PlaybackStatus.Visibility==Visibility.Visible)
  {double width=Math.Min(620,Math.Max(1,VideoLayout.ActualWidth-84));statusPanel?.Place(VideoLayout,(VideoLayout.ActualWidth-width)/2,Math.Max(0,(VideoLayout.ActualHeight-120)/2),width,120);}
  else statusPanel?.Hide();
 }
 void StopControlsPanel()
 {
  if(controlsOwner!=null){controlsOwner.LocationChanged-=PositionControlsPanel;controlsOwner.StateChanged-=PositionControlsPanel;controlsOwner=null;}
  controlsPanel?.Dispose();controlsPanel=null;
  previousPanel?.Dispose();nextPanel?.Dispose();statusPanel?.Dispose();previousPanel=nextPanel=statusPanel=null;
 }
 void UpdateWheelRegion(object? sender,EventArgs e)
 {
  if(wheelInput==null)return;
  if(disposed||!IsLoaded||!IsVisible||hostWindow==null||hostWindow.WindowState==WindowState.Minimized||PresentationSource.FromVisual(VideoViewport)==null)
  {wheelInput.SetRegion(null);return;}
  var start=VideoViewport.PointToScreen(new Point(0,0));
  var end=VideoViewport.PointToScreen(new Point(VideoViewport.ActualWidth,VideoViewport.ActualHeight));
  VideoWheelInput.Region? exclude=null;
  if(ZoomResetButton.IsVisible&&PresentationSource.FromVisual(ZoomResetButton)!=null)
  {
   var l=ZoomResetButton.PointToScreen(new Point());var r=ZoomResetButton.PointToScreen(new Point(ZoomResetButton.ActualWidth,ZoomResetButton.ActualHeight));
   exclude=new(0,(int)l.X,(int)l.Y,(int)r.X,(int)r.Y);
  }
  wheelInput.SetRegion(new VideoWheelInput.Region(new System.Windows.Interop.WindowInteropHelper(hostWindow).Handle,(int)start.X,(int)start.Y,(int)end.X,(int)end.Y,videoWidth>0,exclude,videoPanel?.Handle??0));
 }
 void RenderInput(object? sender,EventArgs e)
 {
  if(e is RenderingEventArgs frame)
  {
   if(frame.RenderingTime==lastRenderingTime)return;
   lastRenderingTime=frame.RenderingTime;
  }
  ProcessInput();
 }
 void ProcessInput()
 {
  VideoWheelInput.Input[] inputs;lock(inputGate){if(pendingInput.Count==0&&!zoomAnimating)return;inputs=pendingInput.ToArray();pendingInput.Clear();}
  if(disposed||!IsLoaded||!IsVisible)return;
  bool moved=false;
  foreach(var input in inputs)
  {
   if(input.Kind==4){panning=false;continue;}
   var point=VideoViewport.PointFromScreen(new Point(input.X,input.Y));
   if(input.Kind==0)ChangeZoom(input.Delta,point);
   else if(input.Kind==1){zoom.Stop();manualZoom=true;panning=true;panOrigin=point;panX=offsetX;panY=offsetY;}
   else if(input.Kind==2&&panning){offsetX=panX+point.X-panOrigin.X;offsetY=panY+point.Y-panOrigin.Y;moved=true;}
   else if(input.Kind==3){if(panning){offsetX=panX+point.X-panOrigin.X;offsetY=panY+point.Y-panOrigin.Y;moved=true;}panning=false;}
  }
  if(zoomAnimating)
  {
   double seconds=zoomClock.Elapsed.TotalSeconds;zoomClock.Restart();
   (videoScale,offsetX,offsetY)=zoom.Step(seconds);
   moved=true;
  }
  VideoViewport.Cursor=VideoOverlay.Cursor=panning?Cursors.SizeAll:Cursors.Arrow;
  if(moved){FitVideo();ShowZoom();}
 }
 void StopWheelInput()
 {
  wheelInput?.Dispose();wheelInput=null;
  if(renderingAttached){CompositionTarget.Rendering-=RenderInput;renderingAttached=false;}
  panning=false;zoom.Stop();VideoViewport.Cursor=VideoOverlay.Cursor=Cursors.Arrow;
  lock(inputGate)pendingInput.Clear();
  if(hostWindow!=null){hostWindow.LocationChanged-=UpdateWheelRegion;hostWindow.StateChanged-=UpdateWheelRegion;hostWindow=null;}
 }


 async void ChangeLoop()
 {
  if(disposed||player==null||restarting)return;
  loop=!loop;store.Settings.VideoLoop=loop;FlushPreferences();
  // Input options are read when playback opens. Preserve position when changing mode.
  if(!network&&playedOnce)
   try{await RestartAsync(Math.Max(0,player.Time),!player.IsPlaying);}
   catch(Exception ex){if(!disposed){PlaybackStatus.Text=ex.Message;PlaybackStatus.Visibility=Visibility.Visible;}}
 }
 void ApplySeek(){if(disposed||player==null||!player.IsSeekable)return;finished=false;player.Position=(float)SeekSlider.Value;}
 void UpdatePlayIcon(bool playing)
 {
  PlayButton.ToolTip=playing?"Pausar · Espaço":"Reproduzir · Espaço";
  PlayGlyph.Data=playing?PauseShape:PlayShape;PlayGlyph.Fill=playing?Brushes.Transparent:UiColors.GreenBrush;
 }
 void PlayClick(object sender,RoutedEventArgs e)=>Toggle();
 void MuteClick(object sender,RoutedEventArgs e){if(!disposed&&player!=null){player.Mute=!player.Mute;store.Settings.VideoMuted=player.Mute;QueuePreferences();}}
 void FullscreenClick(object sender,RoutedEventArgs e)=>FullscreenRequested?.Invoke();
 void PreviousMediaClick(object sender,RoutedEventArgs e)=>NavigateMedia?.Invoke(-1);
 void NextMediaClick(object sender,RoutedEventArgs e)=>NavigateMedia?.Invoke(1);
 void MoreClick(object sender,RoutedEventArgs e)
 {
  if(player==null||disposed)return;
  var menu=new ContextMenu{Style=(Style)FindResource("VideoMenu")};
  MenuItem Item(string title,Action action,bool check=false,bool selected=false)
  {var item=new MenuItem{Header=title,IsCheckable=check,IsChecked=selected};item.Click+=(_,_)=>{if(!disposed)action();};return item;}
  if(!audioOnly){menu.Items.Add(Item("Ampliar vídeo",()=>ChangeZoom(120)));menu.Items.Add(Item("Reduzir zoom",()=>ChangeZoom(-120)));menu.Items.Add(Item("Tamanho original · 100%",OriginalVideo));menu.Items.Add(Item("Preencher janela",FillVideo));menu.Items.Add(Item($"Ajustar vídeo à janela · Ctrl+0 ({videoScale:0%})",ResetZoom));menu.Items.Add(new Separator());}
  var volume=new MenuItem{Header=$"Volume · {VolumeSlider.Value:0.#}% (até 200%)"};
  foreach(var level in new[]{0,25,50,75,100,125,150,175,200})
  {var value=level;volume.Items.Add(Item($"{value}%"+(value==100?" · normal":value>100?" · amplificado":""),()=>VolumeSlider.Value=value,true,Math.Abs(VolumeSlider.Value-value)<.05));}
  menu.Items.Add(volume);
  if(network){menu.Items.Add(Item("Reabrir transmissão",()=>ReconnectRequested?.Invoke()));menu.Items.Add(new Separator());}
  var speed=new MenuItem{Header="Velocidade"};
  foreach(var rate in new[]{.5,.75,1,1.25,1.5,2})
  {var value=rate;speed.Items.Add(Item(value.ToString("0.##",System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))+"×",()=>{if(player.SetRate((float)value)==0){store.Settings.VideoRate=value;QueuePreferences();}},true,Math.Abs(player.Rate-value)<.01));}
  menu.Items.Add(speed);menu.Items.Add(Item("Repetir vídeo",ChangeLoop,true,loop));
  var audio=new MenuItem{Header="Áudio"};
  foreach(var track in player.AudioTrackDescription??Array.Empty<TrackDescription>())
  {var id=track.Id;audio.Items.Add(Item(track.Name,()=>player.SetAudioTrack(id),true,player.AudioTrack==id));}
  audio.IsEnabled=audio.Items.Count>0;menu.Items.Add(audio);
  var subtitles=new MenuItem{Header="Legendas"};
  foreach(var track in player.SpuDescription??Array.Empty<TrackDescription>())
  {var id=track.Id;subtitles.Items.Add(Item(track.Name,()=>player.SetSpu(id),true,player.Spu==id));}
  subtitles.Items.Add(new Separator());subtitles.Items.Add(Item("Carregar legenda SRT…",()=>
  {var dialog=new OpenFileDialog{Title="Abrir legenda",Filter="Legenda SRT|*.srt"};if(dialog.ShowDialog()==true&&!disposed)player.AddSlave(MediaSlaveType.Subtitle,new Uri(dialog.FileName).AbsoluteUri,true);}));
  menu.Items.Add(subtitles);menu.Items.Add(new Separator());
  menu.Items.Add(Item("Voltar 10 segundos · ←",()=>SeekRelative(-10)));menu.Items.Add(Item("Avançar 10 segundos · →",()=>SeekRelative(10)));
  menu.PlacementTarget=MoreButton;menu.IsOpen=true;
 }
 public void SeekRelative(int seconds){if(!disposed&&player!=null&&player.IsSeekable){finished=false;player.Time=Math.Clamp(player.Time+seconds*1000L,0,Math.Max(0,player.Length));}}
 public async void Toggle(){if(disposed||player==null||restarting)return;if(finished){try{await RestartAsync();}catch(Exception ex){if(!disposed){PlaybackStatus.Text=ex.Message;PlaybackStatus.Visibility=Visibility.Visible;}}}else if(player.IsPlaying)player.Pause();else player.SetPause(false);}
 public void Pause(){if(!disposed&&player?.IsPlaying==true)player.Pause();}
 void SavePosition(){if(!network&&(restored||last>0||finished))store.Settings.Positions[path]=last;try{store.Save();}catch(System.IO.IOException){}catch(UnauthorizedAccessException){}}
 void FlushPreferences(){if(disposed)return;preferencesTimer.Stop();store.Save();}
 void QueuePreferences(){preferencesTimer.Stop();preferencesTimer.Start();}
 public void Dispose()
 {
  if(disposed)return;disposed=true;brightnessTimer.Stop();StopControlsPanel();StopWheelInput();artworkCancel.Cancel();if(artworkTask==null)artworkCancel.Dispose();else _=artworkTask.ContinueWith(_=>artworkCancel.Dispose(),TaskScheduler.Default);AudioCover.Source=null;timer.Stop();preferencesTimer.Stop();SavePosition();plane?.Dispose();plane=null;Surface.Dispose();videoPanel?.Dispose();videoPanel=null;
  // Native Stop can block. Keep teardown away from the dispatcher and from the next first frame.
  _=Task.Run(async()=>
  {
   await lifetime.WaitAsync();
   try{if(player!=null){player.Vout-=VideoOutputChanged;player.Playing-=PlaybackStarted;player.Buffering-=Buffering;player.EncounteredError-=PlaybackError;player.EndReached-=PlaybackEnded;player.Stop();player.Dispose();player=null;}}
   catch(Exception ex){System.Diagnostics.Debug.WriteLine(ex);}
   finally{lifetime.Release();}
  });
 }
}
