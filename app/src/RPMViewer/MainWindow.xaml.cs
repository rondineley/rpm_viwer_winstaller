using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using Microsoft.Win32;
using RPMViewer.Services;
using RPMViewer.Viewers;
namespace RPMViewer;
public partial class MainWindow : Window
{
 readonly LibraryStore store=new();
 readonly DispatcherTimer slides=new(){Interval=TimeSpan.FromSeconds(5)};
 CancellationTokenSource? pending;
 FrameworkElement? viewer;
 string? current;string? internetSource;int internetMode;
 string[] neighbors=Array.Empty<string>();
 int index=-1,missingPosition;
 bool fullscreen,closing,navigating,displaying,backdropRefreshQueued;
 WindowState homeState;
 WindowState savedState;
 FilmstripOverlay? filmstrip;FileSystemWatcher? folderWatcher;
 readonly SemaphoreSlim navigationGate=new(1);
 readonly DispatcherTimer folderDebounce=new(){Interval=TimeSpan.FromMilliseconds(400)},folderPoll=new(){Interval=TimeSpan.FromSeconds(2)};
 MediaFloatingPanel? mediaInformation,imageControls,imagePrevious,imageNext;
 Button? imagePreviousButton,imageNextButton;
 readonly TextBlock mediaName=new(){FontSize=12,Foreground=UiColors.GreenBrush,TextTrimming=TextTrimming.CharacterEllipsis};
 readonly TextBlock mediaDescription=new(){FontSize=11,Foreground=UiColors.GreenBrush,TextTrimming=TextTrimming.CharacterEllipsis,Margin=new Thickness(0,5,0,0)};
 string mediaFacts="";
 Window? mediaChrome;bool positioningMediaChrome,checkingClose;
 long request;
 string? navigationDirectory;bool navigationImages;DateTime neighborsUpdated;
 public MainWindow()
 {
  InitializeComponent();RefreshRecent();SetDisplayMode(false);
  PreviewMouseWheel+=(_,e)=>{if(viewer is BrowserViewer browser&&current!=null&&FileKinds.Kind(current)=="Imagens"&&browser.ForwardOutsideWheel(e.Delta,e.GetPosition(browser)))e.Handled=true;};
  Closing+=(_,e)=>
  {
   if(checkingClose){e.Cancel=true;return;}
   checkingClose=true;
   try{if(!CanLeaveViewer())e.Cancel=true;else closing=true;}
   finally{checkingClose=false;}
  };
  if(StartupRecovery.SafeMode){System.Windows.Shell.WindowChrome.SetWindowChrome(this,null);WindowStyle=WindowStyle.SingleBorderWindow;}
  SourceInitialized+=(_,_)=>{DesktopBackdrop.Watch(this,QueueBackdropRefresh);if(!StartupRecovery.SafeMode)try{WindowWorkArea.Attach(this);}catch(Exception ex){AppLog.Write("Falha ao preparar área útil da janela.",ex);}};
  ContentRendered+=(_,_)=>{StartupRecovery.Complete();AppLog.Write("Janela exibida.");if(current==null||(FileKinds.Kind(current) is "Vídeos" or "Áudios"))_=Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle,new Action(VideoEngine.Warmup));if(StartupRecovery.SafeMode)Status.Text="Modo de recuperação: efeitos gráficos desativados nesta sessão.";};
  SizeChanged+=(_,_)=>{ApplyResponsiveLayout();PositionMediaChrome();};
  LocationChanged+=(_,_)=>{PositionMediaChrome();PositionMediaInformation();};
  LayoutUpdated+=(_,_)=>{PositionMediaChrome();PositionMediaInformation();PositionImageControls();PositionFilmstrip();};
  IsVisibleChanged+=(_,_)=>PositionMediaChrome();
  StateChanged+=(_,_)=>{PositionMediaInformation();UpdateCaptionGlyphs();QueueBackdropRefresh();PositionMediaChrome();};
  Activated+=(_,_)=>QueueBackdropRefresh();
  Loaded+=(_,_)=>QueueBackdropRefresh();
  UpdateCaptionGlyphs();
  folderDebounce.Tick+=async(_,_)=>{folderDebounce.Stop();await RefreshCurrentFolder(true);};
  folderPoll.Tick+=async(_,_)=>{if(IsVisible&&WindowState!=WindowState.Minimized&&navigationGate.CurrentCount>0)await RefreshCurrentFolder(false);};folderPoll.Start();
  slides.Tick+=async(_,_)=>await MoveAsync(1);
  Closed+=(_,_)=>{closing=true;folderPoll.Stop();folderDebounce.Stop();folderWatcher?.Dispose();filmstrip?.Dispose();mediaInformation?.Dispose();imageControls?.Dispose();imagePrevious?.Dispose();imageNext?.Dispose();request++;slides.Stop();pending?.Cancel();DisposeViewer();DimmedBackdrop.Apply(this,false);DesktopBackdrop.Apply(this,false);store.Save();};
 }
 async void OpenDialog(object sender,RoutedEventArgs e)
 {
  var dialog=new OpenFileDialog{Title="Abrir no RPM Viewer",Filter="Arquivos compatíveis|*.jpg;*.jpeg;*.png;*.webp;*.bmp;*.gif;*.tif;*.tiff;*.mp4;*.mkv;*.mov;*.avi;*.webm;*.mp3;*.wav;*.flac;*.m4a;*.aac;*.ogg;*.opus;*.wma;*.aif;*.aiff;*.pdf;*.doc;*.docx;*.odt;*.xls;*.xlsx;*.csv;*.ods;*.ppt;*.pptx;*.odp;*.txt;*.md|Todos os arquivos|*.*"};
  dialog.Filter=FileKinds.DialogFilter;
  if(dialog.ShowDialog(this)==true){SetSlides(false);await OpenAsync(dialog.FileName);}
 }
 async void OpenAudio(object sender,RoutedEventArgs e)
 {
  var dialog=new OpenFileDialog{Title="Abrir música",Filter="Músicas e áudios|*.mp3;*.wav;*.flac;*.m4a;*.aac;*.ogg;*.opus;*.wma;*.aif;*.aiff|Todos os arquivos|*.*"};
  if(dialog.ShowDialog(this)==true){SetSlides(false);await OpenAsync(dialog.FileName);}
 }
 async void OpenCode(object sender,RoutedEventArgs e)
 {
  var dialog=new OpenFileDialog{Title="Abrir código ou texto",Filter=FileKinds.CodeFilter};
  if(dialog.ShowDialog(this)!=true)return;
  if(FileKinds.Kind(dialog.FileName)=="Planilhas")
  {await OpenAsync(dialog.FileName);if(current==dialog.FileName)OpenTextEditor(dialog.FileName);}
  else await OpenAsync(dialog.FileName);
 }
 void Home(object sender,RoutedEventArgs e)=>CloseFile();
 void CloseActive(object sender,RoutedEventArgs e)=>CloseFile();
 public sealed record RecentItem(string FullPath)
 {public string Name=>Path.GetFileName(FullPath);public string Folder=>Path.GetDirectoryName(FullPath)??"";public string Format=>Path.GetExtension(FullPath).TrimStart('.').ToUpperInvariant() is {Length:>0} extension?extension:"TEXTO";}
 void RefreshRecent(){RecentFiles.ItemsSource=store.Settings.Recent.Take(5).Select(p=>new RecentItem(p)).ToArray();EmptyRecent.Visibility=store.Settings.Recent.Count==0?Visibility.Visible:Visibility.Collapsed;}
 async void OpenRecent(object sender,RoutedEventArgs e){if(((Button)sender).Tag is string path)await OpenAsync(path);}
 async void OpenCategory(object sender,RoutedEventArgs e){var kind=(string)((Button)sender).Tag;var extensions=kind switch {"Documentos"=>string.Join(";",OfficeFormats.Writer.Select(e=>"*"+e)),"Planilhas"=>string.Join(";",OfficeFormats.Calc.Select(e=>"*"+e)),"Apresentações"=>string.Join(";",OfficeFormats.Impress.Select(e=>"*"+e)),"PDFs"=>"*.pdf","Imagens"=>"*.jpg;*.jpeg;*.png;*.webp;*.bmp;*.gif;*.tif;*.tiff",_=>"*.mp4;*.mkv;*.mov;*.avi;*.webm"};var dialog=new OpenFileDialog{Title="Abrir "+kind,Filter=kind+"|"+extensions};if(dialog.ShowDialog(this)==true){SetSlides(false);await OpenAsync(dialog.FileName);}}
 public async Task OpenAsync(string path,bool? integrated=null)
 {
  if(closing)return;
  try{path=Path.GetFullPath(path);}catch(Exception ex){MessageBox.Show(ex.Message,"RPM Viewer");return;}
  if(!File.Exists(path)){MessageBox.Show("Arquivo indisponível ou sem permissão:\n"+path,"RPM Viewer");return;}
  var kind=FileKinds.Kind(path);
  if(kind==""){MessageBox.Show(OfficeFormats.UnsupportedMessage(path),"RPM Viewer");return;}
  if(!CanLeaveViewer())return;
  if(kind!="Imagens")SetSlides(false);
  var operation=++request;
  try
  {
  pending?.Cancel();var cancellation=new CancellationTokenSource();pending=cancellation;
  DisposeViewer();if(Welcome.Parent is ScrollViewer originalHost)originalHost.Content=null;
  mediaFacts="";internetSource=null;current=path;SetDisplayMode(true);Title=Path.GetFileName(path)+" — RPM Viewer";FileTitle.Text=Path.GetFileName(path);FileTitle.ToolTip=path;
  SetImageControls(false);PrintButton.IsEnabled=false;ZoomLabel.Text="—";
  var loading=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
  loading.Children.Add(new TextBlock{Text="Abrindo arquivo…",HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(12)});
  loading.Children.Add(new ProgressBar{IsIndeterminate=true,Width=180,Height=3});
  var cancelButton=new Button{Content="Cancelar",HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(12)};cancelButton.Click+=(_,_)=>cancellation.Cancel();loading.Children.Add(cancelButton);ViewerHost.Content=loading;
  Status.Text=path;Status.ToolTip=path;
  // Queue folder work after Loaded/render work so enumeration cannot take the first decoding worker.
  bool media=kind is "Imagens" or "Vídeos" or "Áudios";
  if(!string.Equals(navigationDirectory,Path.GetDirectoryName(path),StringComparison.OrdinalIgnoreCase)||navigationImages!=media||!neighbors.Contains(path,StringComparer.OrdinalIgnoreCase))
  {neighbors=new[]{path};index=0;FileCount.Text="1/…";UpdateMediaInformation();}
  _=Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>{if(operation==request&&!closing)_=RefreshNeighborsAsync(path,media,operation,cancellation.Token);}));
   await System.Windows.Threading.Dispatcher.Yield(DispatcherPriority.Background);
   cancellation.Token.ThrowIfCancellationRequested();if(operation!=request||closing)return;
   var ext=Path.GetExtension(path).ToLowerInvariant();FrameworkElement next;
   if(OfficeFormats.IsOffice(path)&&ext!=".csv"&&ext!=".xls")
   {
    var office=new OfficeWorkspace(path,store,cancellation.Token);
    next=office;
   }
   else if(kind=="Código e texto")
   {
    var editor=new TextEditorViewer(path,cancellation.Token,store);
    editor.PathChanged+=saved=>{if(operation!=request)return;current=saved;FileTitle.Text=Path.GetFileName(saved);FileTitle.ToolTip=saved;Title=Path.GetFileName(saved)+" — RPM Viewer";store.MarkRecent(saved);};
    next=editor;
   }
   else if(kind is "Vídeos" or "Áudios")
   {var video=new VideoViewer(path,store,cancellation.Token);video.MediaDetailsChanged+=facts=>{if(operation==request){mediaFacts=facts;UpdateMediaInformation();}};video.FullscreenRequested+=()=>SetFullscreen(!fullscreen);video.NavigateMedia+=async direction=>await MoveAsync(direction);next=video;}
   else if(kind=="Imagens"&&ext is not ".gif")
   {
    var image=new ImageViewer(path,cancellation.Token);
    image.ImageStateChanged+=(width,height,zoom)=>{if(operation!=request)return;ZoomLabel.Text=$"{zoom}%";Status.Text=$"{width}×{height}";SetMediaFacts($"{width} × {height}");};
    image.Ready+=()=>{if(operation!=request)return;PrintButton.IsEnabled=true;SetImageControls(true);};next=image;
   }
   else if(ext==".xls")next=new SheetViewer(path,cancellation.Token);
   else if(ext==".csv")next=new TextEditorViewer(path,cancellation.Token,store);
   else if(ext==".pdf")
   {var browser=new BrowserViewer(path,cancellation.Token);browser.Ready+=()=>{if(operation==request)PrintButton.IsEnabled=true;};browser.Shortcut+=key=>HandleBrowserKey(key);next=browser;}
   else
   {
    var display=path;
    cancellation.Token.ThrowIfCancellationRequested();if(operation!=request||closing)return;
    if(Path.GetExtension(display).Equals(".pdf",StringComparison.OrdinalIgnoreCase))
    {var pdf=new PdfViewer(display,store,cancellation.Token);pdf.Ready+=()=>{if(operation==request)PrintButton.IsEnabled=true;};next=pdf;}
    else
    {
    var browser=new BrowserViewer(display,cancellation.Token);
    browser.NavigateImage+=async direction=>await MoveAsync(direction);
    browser.ToggleSlides+=()=>SetSlides(!slides.IsEnabled);
    browser.ImageStateChanged+=(width,height,zoom)=>{if(operation!=request)return;ZoomLabel.Text=$"{zoom}%";Status.Text=$"{new FileInfo(path).Length/1024d:N0}K   {width}×{height}";SetMediaFacts($"{width} × {height}");};
    browser.Ready+=()=>{if(operation!=request)return;PrintButton.IsEnabled=true;SetImageControls(kind=="Imagens");};
    browser.Shortcut+=key=>HandleBrowserKey(key);
    next=browser;
    }
   }
   if(operation!=request||closing||cancellation.IsCancellationRequested){(next as IDisposable)?.Dispose();cancellation.Token.ThrowIfCancellationRequested();return;}
   viewer=next;ViewerHost.Content=next;if(next is SheetViewer or StyledSheetViewer or TextEditorViewer or OfficeWorkspace)PrintButton.IsEnabled=true;UpdateViewerChrome();store.MarkRecent(path);
   Status.Text=$"{kind}   ·   {new FileInfo(path).Length/1024d:N0} KB";
  }
  catch(OperationCanceledException){if(operation==request&&!closing)ShowError("Abertura cancelada.",path);}
  catch(Exception ex){AppLog.Write("Falha ao abrir arquivo.",ex);if(operation==request&&!closing)ShowError(ex.Message,path);}
 }
 bool HasFilmstrip=>store.Settings.ShowFilmstrip&&displaying&&current!=null&&FileNavigation.IsVisualMedia(current);
 internal double MediaOverlayHeight(double width,double height,bool video)=>MediaStageLayout.OverlayHeight(width,height,HasFilmstrip,video);
 async Task RefreshCurrentFolder(bool force)
 {if(current!=null&&FileNavigation.IsVisualMedia(current)&&!closing)await RefreshNeighborsAsync(current,true,request,pending?.Token??CancellationToken.None,force);}
 void WatchFolder(string directory)
 {
  if(folderWatcher?.Path.Equals(directory,StringComparison.OrdinalIgnoreCase)==true)return;
  folderWatcher?.Dispose();folderWatcher=null;
  try
  {
   folderWatcher=new FileSystemWatcher(directory){NotifyFilter=NotifyFilters.FileName|NotifyFilters.LastWrite|NotifyFilters.Size,IncludeSubdirectories=false};
   void Changed(){if(closing||Dispatcher.HasShutdownStarted)return;try{Dispatcher.BeginInvoke(new Action(()=>{if(!closing){folderDebounce.Stop();folderDebounce.Start();}}));}catch(InvalidOperationException){}}
   folderWatcher.Created+=(_,e)=>{if(FileNavigation.IsVisualMedia(e.FullPath))Changed();};folderWatcher.Deleted+=(_,e)=>{if(FileNavigation.IsVisualMedia(e.FullPath))Changed();};folderWatcher.Renamed+=(_,e)=>{if(FileNavigation.IsVisualMedia(e.FullPath)||FileNavigation.IsVisualMedia(e.OldFullPath))Changed();};folderWatcher.Changed+=(_,e)=>{if(FileNavigation.IsVisualMedia(e.FullPath))Changed();};folderWatcher.Error+=(_,_)=>Changed();folderWatcher.EnableRaisingEvents=true;
  }
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or ArgumentException){AppLog.Write("Monitoramento da pasta indisponível; atualização periódica mantida.",ex);}
 }
 async Task RefreshNeighborsAsync(string path,bool mediaOnly,long operation,CancellationToken token,bool force=false)
 {
  bool locked=false;
  try
  {
   await navigationGate.WaitAsync(token);locked=true;if(operation!=request||closing)return;
   string directory=Path.GetDirectoryName(path)!;bool visual=FileNavigation.IsVisualMedia(path);
   string[] files;string sourceOrder="Nome natural";
   if(visual)
   {
    var explorer=store.Settings.FollowExplorerOrder?await ExplorerFolderOrder.TryReadAsync(directory,token):null;
    if(explorer!=null)
    {
     files=await Task.Run(()=>explorer.Files.Where(File.Exists).ToArray(),token);sourceOrder="Ordem da janela do Explorador";
     var preference=new FolderOrderPreference(explorer.Sort,explorer.Descending);
     if(!store.Settings.FolderOrders.TryGetValue(directory,out var old)||old!=preference){store.Settings.FolderOrders[directory]=preference;while(store.Settings.FolderOrders.Count>128)store.Settings.FolderOrders.Remove(store.Settings.FolderOrders.Keys.First());store.Save();}
    }
    else
    {
     var sort=store.Settings.FolderOrders.GetValueOrDefault(directory)??new FolderOrderPreference();
     files=await Task.Run(()=>FileNavigation.SortVisualFiles(Directory.EnumerateFiles(directory),sort.Sort,sort.Descending,token),token);
     sourceOrder=$"Ordenação local: {FileNavigation.SortLabel(sort.Sort)}{(sort.Descending?" · decrescente":"")}. Janela do Explorador indisponível ou acompanhamento desativado.";
    }
   }
   else files=await Task.Run(()=>FileKinds.Kind(path)=="Áudios"?FileNavigation.ReadAudioFolder(directory,token):FileNavigation.ReadFolder(directory,false,token),token);
   if(operation!=request||closing||token.IsCancellationRequested)return;
   var previousIndex=index;neighbors=files;navigationDirectory=directory;navigationImages=mediaOnly;neighborsUpdated=DateTime.UtcNow;
   index=Array.FindIndex(neighbors,p=>p.Equals(current,StringComparison.OrdinalIgnoreCase));if(index>=0)missingPosition=index;else if(previousIndex>=0)missingPosition=previousIndex;FileCount.Text=$"{(index>=0?(index+1).ToString():"—")}/{neighbors.Length}";FileCount.ToolTip=sourceOrder;
   WatchFolder(directory);UpdateMediaInformation();UpdateFilmstrip(force);
  }
  catch(OperationCanceledException){}
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException)
  {if(operation==request&&!closing){FileCount.ToolTip="Não foi possível atualizar a pasta. O arquivo aberto foi preservado.";AppLog.Write("Atualizando sequência da pasta.",ex);}}
  finally{if(locked)navigationGate.Release();}
 }
 void UpdateFilmstrip(bool force=false)
 {
  if(!HasFilmstrip){filmstrip?.Hide();return;}
  if(filmstrip==null)
  {
   filmstrip=new FilmstripOverlay(this);filmstrip.Open+=async path=>{if(navigating||closing||path.Equals(current,StringComparison.OrdinalIgnoreCase))return;navigating=true;try{await OpenAsync(path);}finally{navigating=false;}};
   filmstrip.Move+=async direction=>await MoveAsync(direction);
  }
  filmstrip.SetFiles(neighbors,current,force);PositionFilmstrip();
 }
 void PositionFilmstrip(){if(HasFilmstrip&&!closing)filmstrip?.Place(ViewerHost);else filmstrip?.Hide();}
 void SetDisplayMode(bool display)
 {
  if(display&&!displaying){homeState=WindowState;if(!fullscreen)WindowState=WindowState.Maximized;}
  else if(!display&&displaying&&!fullscreen)WindowState=homeState;
  displaying=display;
  HomeTitleBar.Visibility=HomeRibbon.Visibility=display?Visibility.Collapsed:Visibility.Visible;
  DisplayHeader.Visibility=display?Visibility.Visible:Visibility.Collapsed;
  Background=ViewerHost.Background=Brushes.Black;
  ViewerHost.Foreground=UiColors.GreenBrush;
  DisplayHeader.Background=(Brush)FindResource("TitleStrip");BottomBar.Background=Brushes.Transparent;
  ViewerHost.Resources["Fg"]=(Brush)FindResource("Fg");ViewerHost.Resources["Bg"]=Brushes.Black;ViewerHost.Resources["Panel"]=(Brush)FindResource("Panel");
  FileCount.Foreground=ZoomLabel.Foreground=(Brush)FindResource("Fg");
  foreach(var b in new[]{FooterDetails,FooterPrevious,FooterNext,FooterRotateLeft,FooterRotate,FooterOriginal,FooterCenter,FooterFullscreen,ZoomPicker,ZoomOutButton,ZoomInButton,SlidesButton})b.Foreground=(Brush)FindResource("Fg");
  UpdateViewerChrome();ApplyResponsiveLayout();
 }
 void QueueBackdropRefresh()
 {
  if(backdropRefreshQueued||closing)return;backdropRefreshQueued=true;
  Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle,new Action(()=>{backdropRefreshQueued=false;if(!closing)UpdateMediaBackdrop(true);}));
 }
 string BackdropDescription=>DimmedBackdrop.IsActive(this)?"Fundo escurecido e translúcido, sem desfoque nativo. A mídia e os controles ficam em janelas separadas opacas.":DesktopBackdrop.Describe(this);
 void UpdateMediaBackdrop(bool refresh=false)
 {
  bool media=displaying&&BackdropPolicy.UsesMediaBackdrop(current==null?null:FileKinds.Kind(current),viewer is ImageViewer,viewer is BrowserViewer,viewer is VideoViewer,internetSource!=null);
  bool dim=media&&store.Settings.MediaGlass&&store.Settings.MediaDimBackdrop&&!StartupRecovery.SafeMode&&!SystemParameters.HighContrast;
  if(dim)DesktopBackdrop.Apply(this,false);
  bool dimApplied=DimmedBackdrop.Apply(this,dim,store.Settings.MediaDimPercent);
  bool glass=!dim&&DesktopBackdrop.Apply(this,media&&store.Settings.MediaGlass&&!StartupRecovery.SafeMode,refresh,store.Settings.MediaClearBackdrop);
  Background=dim?new SolidColorBrush(Color.FromRgb(26,32,28)):glass?Brushes.Transparent:Brushes.Black;
  ViewerHost.Background=Brushes.Transparent;
  var tint=BackdropPolicy.TintOpacity(DesktopBackdrop.UsesSystemAcrylic(this),BackdropPolicy.TransparencyToDim(store.Settings.MediaTransparencyPercent));
  DesktopBackdrop.SetTint(this,tint);
  WindowFrame.Background=dim?new SolidColorBrush(Color.FromRgb(26,32,28)):glass?new SolidColorBrush(Color.FromArgb((byte)Math.Round(tint*255),12,14,16)):Brushes.Transparent;
  WindowFrame.CornerRadius=new CornerRadius(WindowState==WindowState.Normal?10:0);
  WindowFrame.BorderThickness=new Thickness(!media&&WindowState==WindowState.Normal?1:0);
  DesktopBackdrop.ApplyCorners(this);
 }
 void ApplyResponsiveLayout()
 {
  CategoryGrid.Columns=ActualWidth<880?3:6;
  HomeSlogan.Visibility=ActualWidth<1050?Visibility.Collapsed:Visibility.Visible;
  Status.MaxWidth=Math.Clamp(Math.Min(ActualWidth-26,760)-620,0,120);
  DisplayFileName.MaxWidth=double.PositiveInfinity;
 }
 void UpdateViewerChrome()
 {
  UpdateMediaBackdrop();
  bool video=displaying&&(internetSource!=null||(current!=null&&(FileKinds.Kind(current) is "Vídeos" or "Áudios")));
  bool image=displaying&&current!=null&&FileKinds.Kind(current)=="Imagens";
  bool media=image||video;
  // Media stage inspired by a desktop photo viewer: quiet chrome and corner actions.
  DisplayHeader.Background=media?(Brush)FindResource("CaptionHitSurface"):(Brush)FindResource("TitleStrip");
  DisplayFileName.Visibility=media?Visibility.Collapsed:Visibility.Visible;
  DisplayActions.Opacity=media ? .72 : 1;
  DisplayOpenButton.Background=media?Brushes.Transparent:new SolidColorBrush(Color.FromRgb(10,46,25));
  FooterSurface.Background=image?Brushes.Transparent:new SolidColorBrush(Color.FromArgb(242,11,11,14));
  FooterSurface.BorderThickness=new Thickness(image?0:1);
  FooterSurface.Margin=image?new Thickness(8,2,8,6):new Thickness(12,4,12,6);
  Grid.SetRowSpan(ViewerHost,image?2:1);
  EditOfficeButton.Visibility=displaying&&viewer is not OfficeWorkspace&&current!=null&&IsEditableOffice(current)?Visibility.Visible:Visibility.Collapsed;
  SideNavigation.Visibility=displaying&&!video&&viewer is not OfficeWorkspace&&current!=null&&FileKinds.Kind(current)!="Código e texto"?Visibility.Visible:Visibility.Collapsed;
  FooterFileInfo.Visibility=image?Visibility.Collapsed:Visibility.Visible;
  FooterPrevious.Visibility=FooterNext.Visibility=Visibility.Collapsed;
  DisplayImageTools.Visibility=Visibility.Collapsed;
  DisplayPrint.Visibility=media?Visibility.Collapsed:Visibility.Visible;
  foreach(var button in new[]{FooterRotateLeft,FooterRotate,FooterOriginal,FooterCenter,ZoomPicker,ZoomInButton,ZoomOutButton,SlidesButton})button.Visibility=image?Visibility.Visible:Visibility.Collapsed;
  TopBar.Visibility=media?Visibility.Collapsed:Visibility.Visible;
  bool footerVisible=displaying&&!video&&(!fullscreen||image);
  BottomBar.Visibility=footerVisible?Visibility.Visible:Visibility.Collapsed;
  ViewerHost.Margin=current!=null&&FileKinds.Kind(current)=="PDFs"?new Thickness(42,0,42,0):new Thickness(0);
  TopHeight.Height=new GridLength(media?0:displaying?24:76);
  UpdateMediaChrome(media);
  BottomHeight.Height=new GridLength(footerVisible&&!image?44:0);
  UpdateImageControls(image);
  UpdateMediaInformation();UpdateFilmstrip();
 }
 void UpdateImageControls(bool image)
 {
  if(image)
  {
   if(imageControls==null)
   {
    FooterSurface.SetBinding(VisibilityProperty,new System.Windows.Data.Binding("Visibility"){Source=BottomBar});
    FooterRotateLeft.SetBinding(IsEnabledProperty,new System.Windows.Data.Binding("IsEnabled"){Source=RotateButton});
    FooterRotate.SetBinding(IsEnabledProperty,new System.Windows.Data.Binding("IsEnabled"){Source=RotateButton});
    FooterOriginal.SetBinding(IsEnabledProperty,new System.Windows.Data.Binding("IsEnabled"){Source=OriginalButton});
    FooterCenter.SetBinding(IsEnabledProperty,new System.Windows.Data.Binding("IsEnabled"){Source=FitButton});
    ((Grid)WindowFrame.Child).Children.Remove(FooterSurface);
    FooterSurface.Effect=new System.Windows.Media.Effects.DropShadowEffect{Color=Colors.Black,BlurRadius=4,Opacity=.9,ShadowDepth=0};
    imageControls=new MediaFloatingPanel(this,FooterSurface,keys:MediaKeys,clear:true);
    var buttons=SideNavigation.Children.OfType<Button>().ToArray();
    imagePreviousButton=buttons[0];imageNextButton=buttons[1];
    SideNavigation.Children.Remove(imagePreviousButton);SideNavigation.Children.Remove(imageNextButton);
    imagePrevious=new MediaFloatingPanel(this,imagePreviousButton,keys:MediaKeys,clear:true);
    imageNext=new MediaFloatingPanel(this,imageNextButton,keys:MediaKeys,clear:true);
   }
   PositionImageControls();
  }
  else if(imageControls!=null)
  {
   imageControls.Dispose();imageControls=null;
   imagePrevious?.Dispose();imageNext?.Dispose();imagePrevious=imageNext=null;
   if(imagePreviousButton!=null)SideNavigation.Children.Add(imagePreviousButton);
   if(imageNextButton!=null)SideNavigation.Children.Add(imageNextButton);
   imagePreviousButton=imageNextButton=null;FooterSurface.Effect=null;
   ((Grid)WindowFrame.Child).Children.Add(FooterSurface);
  }
 }
 void PositionImageControls()
 {
  if(imageControls==null)return;
  if(closing||!HasMediaInformation||current==null||FileKinds.Kind(current)!="Imagens") {imageControls.Hide();imagePrevious?.Hide();imageNext?.Hide();return;}
  var box=MediaOverlayLayout.Calculate(ViewerHost.ActualWidth,MediaOverlayHeight(ViewerHost.ActualWidth,ViewerHost.ActualHeight,false),400,44).Controls;
  imageControls.Place(ViewerHost,box.X,box.Y,box.Width,box.Height);
  double middle=Math.Max(0,(ViewerHost.ActualHeight-40)/2);
  imagePrevious?.Place(ViewerHost,0,middle,42,40);
  imageNext?.Place(ViewerHost,Math.Max(0,ViewerHost.ActualWidth-42),middle,42,40);
 }
 // The native video cannot share WPF airspace with caption buttons. Reuse the
 // real header in a transparent owned window, above the video without reserving a row.
 void UpdateMediaChrome(bool media)
 {
  if(media)
  {
   if(mediaChrome==null)
   {
    TopBar.Children.Remove(DisplayHeader);
    mediaChrome=new Window{Owner=this,Content=DisplayHeader,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,ShowInTaskbar=false,ShowActivated=false,Topmost=false,Height=24,Width=Math.Max(1,WindowFrame.ActualWidth),Title="RPM Viewer · Controles"};
    mediaChrome.SourceInitialized+=(sender,_)=>MediaCaptionInput.Attach((Window)sender!);
    mediaChrome.PreviewKeyDown+=(sender,e)=>
    {
     if(e.Key==Key.System&&e.SystemKey==Key.F4){e.Handled=true;RequestClose();}
     else Keys(sender,e);
    };
    mediaChrome.Closed+=(_,_)=>mediaChrome=null;
   }
   PositionMediaChrome();
  }
  else if(mediaChrome!=null)
  {
   mediaChrome.Hide();mediaChrome.Content=null;
   if(!TopBar.Children.Contains(DisplayHeader))TopBar.Children.Add(DisplayHeader);
  }
 }
 void PositionMediaChrome()
 {
  if(mediaChrome==null||closing||positioningMediaChrome)return;
  positioningMediaChrome=true;
  try
  {
  bool media=displaying&&((current!=null&&(FileKinds.Kind(current) is "Imagens" or "Vídeos" or "Áudios"))||internetSource!=null);
  if(!media||!IsVisible||WindowState==WindowState.Minimized||PresentationSource.FromVisual(WindowFrame) is not {} source)
  {if(mediaChrome.IsVisible)mediaChrome.Hide();return;}
  if(mediaChrome.Content==null)
  {TopBar.Children.Remove(DisplayHeader);mediaChrome.Content=DisplayHeader;}
  var point=source.CompositionTarget.TransformFromDevice.Transform(WindowFrame.PointToScreen(new Point()));
  double width=Math.Max(1,WindowFrame.ActualWidth);
  if(double.IsNaN(mediaChrome.Left)||Math.Abs(mediaChrome.Left-point.X)>.1)mediaChrome.Left=point.X;
  if(double.IsNaN(mediaChrome.Top)||Math.Abs(mediaChrome.Top-point.Y)>.1)mediaChrome.Top=point.Y;
  if(Math.Abs(mediaChrome.Width-width)>.1)mediaChrome.Width=width;
  if(!mediaChrome.IsVisible)mediaChrome.Show();
  }
  finally{positioningMediaChrome=false;}
 }
 void SetMediaFacts(string facts){if(mediaFacts==facts)return;mediaFacts=facts;UpdateMediaInformation();}
 bool HasMediaInformation=>displaying&&(current!=null&&FileKinds.Kind(current) is "Imagens" or "Vídeos"||internetSource!=null&&viewer is VideoViewer);
 void UpdateMediaInformation()
 {
  if(closing)return;
  if(!HasMediaInformation){mediaInformation?.Hide();return;}
  if(mediaInformation==null)
  {
   var text=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,2,0,0)};
   text.Children.Add(mediaName);text.Children.Add(mediaDescription);
   text.Effect=new System.Windows.Media.Effects.DropShadowEffect{Color=Colors.Black,Opacity=.9,BlurRadius=5,ShadowDepth=1};
   mediaInformation=new MediaFloatingPanel(this,text,true);
  }
  if(current!=null)
  {
   mediaName.Text=Path.GetFileName(current)+"  ·  "+FileCount.Text.Replace("/"," de ");
   try
   {
    var file=new FileInfo(current);
    mediaDescription.Text=string.Join(" · ",new[]{Path.GetDirectoryName(current) is {} folder?Path.GetFileName(folder):"",$"{file.Length/1024d:N0} KB",mediaFacts,file.LastWriteTime.ToString("dd/MM/yyyy HH:mm")}.Where(v=>!string.IsNullOrWhiteSpace(v)));
   }
   catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){mediaDescription.Text="Arquivo indisponível · "+mediaFacts;}
  }
  else{mediaName.Text=FileTitle.Text;mediaDescription.Text=new Uri(internetSource!).Host+(mediaFacts.Length>0?" · "+mediaFacts:"");}
  PositionMediaInformation();
 }
 void PositionMediaInformation()
 {
  if(mediaInformation==null)return;
  if(closing||!HasMediaInformation||!IsVisible||ViewerHost.ActualWidth<=0||ViewerHost.ActualHeight<=0||WindowState==WindowState.Minimized){mediaInformation.Hide();return;}
  bool video=viewer is VideoViewer;
  var bounds=MediaOverlayLayout.Calculate(ViewerHost.ActualWidth,MediaOverlayHeight(ViewerHost.ActualWidth,ViewerHost.ActualHeight,video),video?600:400,video?48:44).Information;
  mediaInformation.Place(ViewerHost,bounds.X,bounds.Y,bounds.Width,bounds.Height);
 }
 void ShowError(string message,string path)
 {
  DisposeViewer();
  var panel=new StackPanel{MaxWidth=620,Margin=new Thickness(28)};
  panel.Children.Add(new TextBlock{Text="Não foi possível abrir este arquivo",FontSize=22,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)});
  panel.Children.Add(new TextBlock{Text=message,TextWrapping=TextWrapping.Wrap,Opacity=.75,Margin=new Thickness(0,0,0,22)});
  var actions=new WrapPanel();
  void Action(string text,RoutedEventHandler click){var button=new Button{Content=text,Margin=new Thickness(0,4,8,4),Padding=new Thickness(14,8,14,8)};button.Click+=click;actions.Children.Add(button);}
  Action("Tentar novamente",async(_,_)=>await OpenAsync(path));Action("Outro arquivo…",OpenDialog);Action("Voltar ao início",Home);panel.Children.Add(actions);
  ViewerHost.Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,VerticalContentAlignment=VerticalAlignment.Center,HorizontalContentAlignment=HorizontalAlignment.Center};Status.Text="Falha na abertura";Status.ToolTip=message;
 }
 bool CanLeaveViewer()=>viewer switch{TextEditorViewer text=>text.ConfirmLeave(),OfficeWorkspace office=>office.ConfirmLeave(),_=>true};
 void DisposeViewer(){var previous=viewer as IDisposable;viewer=null;if(!closing)UpdateMediaBackdrop();try{previous?.Dispose();}catch(Exception ex){AppLog.Write("Falha ao liberar visualizador.",ex);}}
 void SetImageControls(bool enabled){foreach(var button in new[]{RotateButton,FitButton,OriginalButton,ZoomPicker,ZoomOutButton,ZoomInButton,SlidesButton})button.IsEnabled=enabled;}
 async Task MoveAsync(int direction)
 {
  if(navigating||current==null||closing)return;navigating=true;
  try
  {
   // Images and videos share the folder's media sequence.
   var before=neighbors;var opened=current;
   await RefreshNeighborsAsync(opened,FileKinds.Kind(opened) is "Imagens" or "Vídeos" or "Áudios",request,pending?.Token??CancellationToken.None);
   if(current!=opened||closing)return;
   var next=FileNavigation.NextFresh(opened,before,neighbors,direction,missingPosition);
   if(next==null)return;
   await OpenAsync(next);
  }finally{navigating=false;}
 }
 async void Previous(object sender,RoutedEventArgs e)=>await MoveAsync(-1);
 async void Next(object sender,RoutedEventArgs e)=>await MoveAsync(1);
 async Task ImageCommand(string command){if(viewer is ImageViewer image)await image.CommandAsync(command);else if(viewer is BrowserViewer browser)await browser.CommandAsync(command);}
 async void Rotate(object sender,RoutedEventArgs e)=>await ImageCommand("rotate");
 async void RotateLeft(object sender,RoutedEventArgs e)=>await ImageCommand("rotateleft");
 async void Fill(object sender,RoutedEventArgs e)=>await ImageCommand("fill");
 async void Fit(object sender,RoutedEventArgs e)=>await ImageCommand("fit");
 async void Original(object sender,RoutedEventArgs e)=>await ImageCommand("original");
 async void ZoomOut(object sender,RoutedEventArgs e)=>await ImageCommand("out");
 async void ZoomIn(object sender,RoutedEventArgs e)=>await ImageCommand("in");
 void ToggleSlides(object sender,RoutedEventArgs e)=>SetSlides(!slides.IsEnabled);
 void SetSlides(bool enabled){if(enabled&&current!=null&&FileKinds.Kind(current)=="Imagens"){slides.Start();UpdateSlidesButton(true);}else{slides.Stop();UpdateSlidesButton(false);}}
 void UpdateSlidesButton(bool playing){SlidesButton.ToolTip=playing?"Parar apresentação de imagens":"Apresentação de imagens";if(SlidesButton.Content is Viewbox box&&box.Child is System.Windows.Shapes.Path path)path.Data=Geometry.Parse(playing?"M1 3H15V13H1Z M6 5V11 M10 5V11":"M1 3H15V13H1Z M6 5L11 8L6 11Z");}
 async void BrowseFolder(object sender,RoutedEventArgs e){var dialog=new OpenFolderDialog{Title="Abrir pasta"};if(dialog.ShowDialog(this)!=true)return;try{var first=await Task.Run(()=>FileNavigation.ReadFolder(dialog.FolderName,false,CancellationToken.None).FirstOrDefault());if(first==null){MessageBox.Show("Nenhum arquivo compatível nesta pasta.","RPM Viewer");return;}SetSlides(false);await OpenAsync(first);}catch(Exception ex){MessageBox.Show(ex.Message,"RPM Viewer");}}
 void CopyFile(object sender,RoutedEventArgs e){if(current==null)return;var data=new DataObject();data.SetData(DataFormats.FileDrop,new[]{current});data.SetData(DataFormats.UnicodeText,current);Clipboard.SetDataObject(data,true);Status.Text="Arquivo copiado";}
 void FileDetails(object sender,RoutedEventArgs e){if(current==null)return;var f=new FileInfo(current);MessageBox.Show($"{f.FullName}\n\n{f.Length:N0} bytes\nModificado em {f.LastWriteTime:g}","Detalhes do arquivo");}
 void ZoomMenu(object sender,RoutedEventArgs e){if(current==null||FileKinds.Kind(current)!="Imagens")return;var menu=new ContextMenu();foreach(var percent in new[]{25,50,60,75,100,125,150,200,300,500}){var item=new MenuItem{Header=percent+"%"};item.Click+=async(_,_)=>{if(viewer is ImageViewer image)image.SetZoom(percent);else if(viewer is BrowserViewer browser)await browser.ZoomAsync(percent);};menu.Items.Add(item);}menu.PlacementTarget=ZoomPicker;menu.IsOpen=true;}
 async void Print(object sender,RoutedEventArgs e){if(viewer is OfficeWorkspace office)await office.PrintAsync();else if(viewer is TextEditorViewer editor)editor.Print();else if(viewer is PdfViewer pdf)await pdf.PrintAsync();else if(viewer is ImageViewer image)await image.PrintAsync();else if(viewer is BrowserViewer browser)await browser.PrintAsync();else if(viewer is SheetViewer or StyledSheetViewer)await SheetPagesAsync(true);}
 void NewWindow()
 {
  try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath??throw new IOException("Executável indisponível.")){UseShellExecute=true});}
  catch(Exception ex){MessageBox.Show(this,"Não foi possível abrir outra janela.\n"+ex.Message,"RPM Viewer");}
 }
 void More(object sender,RoutedEventArgs e)
 {
  var menu=new ContextMenu();
  void Item(string text,Action action,bool enabled=true){var item=new MenuItem{Header=text,IsEnabled=enabled};item.Click+=(_,_)=>action();menu.Items.Add(item);}
  Item("Nova janela · Ctrl+N",NewWindow);
  var previews=new MenuItem{Header="Miniaturas na parte inferior",IsCheckable=true,IsChecked=store.Settings.ShowFilmstrip};previews.Click+=(_,_)=>{store.Settings.ShowFilmstrip=previews.IsChecked;store.Save();UpdateFilmstrip();};menu.Items.Add(previews);
  var follow=new MenuItem{Header="Seguir ordem da janela do Explorador",IsCheckable=true,IsChecked=store.Settings.FollowExplorerOrder};follow.Click+=async(_,_)=>{store.Settings.FollowExplorerOrder=follow.IsChecked;store.Save();await RefreshCurrentFolder(false);};menu.Items.Add(follow);
  var ordering=new MenuItem{Header="Ordenação quando o Explorador não estiver disponível"};
  foreach(var option in new[]{("Nome","Name"),("Data de modificação","Modified"),("Data de criação","Created"),("Tamanho","Size"),("Tipo","Type")})
  {var sort=option.Item2;var item=new MenuItem{Header=option.Item1};item.Click+=async(_,_)=>{if(current==null)return;var dir=Path.GetDirectoryName(current)!;var old=store.Settings.FolderOrders.GetValueOrDefault(dir)??new FolderOrderPreference();store.Settings.FolderOrders[dir]=old with{Sort=sort};store.Save();await RefreshCurrentFolder(false);};ordering.Items.Add(item);}
  var reverse=new MenuItem{Header="Inverter ordem local"};reverse.Click+=async(_,_)=>{if(current==null)return;var dir=Path.GetDirectoryName(current)!;var old=store.Settings.FolderOrders.GetValueOrDefault(dir)??new FolderOrderPreference();store.Settings.FolderOrders[dir]=old with{Descending=!old.Descending};store.Save();await RefreshCurrentFolder(false);};ordering.Items.Add(reverse);menu.Items.Add(ordering);
  var glass=new MenuItem{Header="Fundo transparente",IsCheckable=true,IsChecked=store.Settings.MediaGlass,IsEnabled=!StartupRecovery.SafeMode&&OperatingSystem.IsWindowsVersionAtLeast(10,0,17763),ToolTip=BackdropDescription};
  glass.Click+=(_,_)=>{store.Settings.MediaGlass=glass.IsChecked;store.Save();UpdateMediaBackdrop(true);};menu.Items.Add(glass);
  var effect=new MenuItem{Header="Efeito do fundo"};
  foreach(var option in new[]{("Escurecido · estilo da referência",0),("Vidro suave · Windows 11",1),("Acrílico · desfoque do Windows",2)})
  {var value=option.Item2;var item=new MenuItem{Header=option.Item1,IsCheckable=true,IsChecked=value==0?store.Settings.MediaDimBackdrop:!store.Settings.MediaDimBackdrop&&store.Settings.MediaClearBackdrop==(value==1)};item.Click+=(_,_)=>{store.Settings.MediaDimBackdrop=value==0;store.Settings.MediaClearBackdrop=value==1;store.Save();UpdateMediaBackdrop(true);};effect.Items.Add(item);}menu.Items.Add(effect);
  var shade=new MenuItem{Header="Escurecimento do novo fundo"};
  foreach(var option in new[]{("Leve · 45%",45d),("Equilibrado · 65%",65d),("Referência · 85%",85d),("Mais escuro · 92%",92d)})
  {var level=option.Item2;var item=new MenuItem{Header=option.Item1,IsCheckable=true,IsChecked=Math.Abs(store.Settings.MediaDimPercent-level)<.01};item.Click+=(_,_)=>{store.Settings.MediaDimPercent=level;store.Save();UpdateMediaBackdrop();};shade.Items.Add(item);}menu.Items.Add(shade);
  var dim=new MenuItem{Header="Transparência extra do modo vidro"};
  foreach(var option in new[]{("Máxima · 98%",98d),("Muito transparente · 90%",90d),("Equilibrado · 75%",75d),("Mais escuro · 40%",40d)})
  {var value=option.Item2;var item=new MenuItem{Header=option.Item1,IsCheckable=true,IsChecked=Math.Abs(store.Settings.MediaTransparencyPercent-value)<.01};item.Click+=(_,_)=>{store.Settings.MediaTransparencyPercent=value;store.Save();UpdateMediaBackdrop();};dim.Items.Add(item);}menu.Items.Add(dim);
  Item("Reaplicar efeito do fundo",()=>UpdateMediaBackdrop(true));
  Item("Informações sobre o fundo…",()=>MessageBox.Show(this,BackdropDescription+"\n\nWindows: "+Environment.OSVersion.Version+"\nO retorno da API não confirma o resultado visual. Economia de energia, RDP e políticas do sistema podem alterar o efeito.","Fundo de vidro"));
  Item("Miniaturas no Explorador…",()=>MessageBox.Show(this,"No Explorador do Windows, use a exibição de ícones médios, grandes ou extragrandes.\n\nEm Opções de Pasta > Modo de Exibição, deixe desmarcada a opção ‘Sempre mostrar ícones, nunca miniaturas’. Para ver o símbolo pequeno do RPM sobre a prévia, defina o RPM Viewer como aplicativo padrão para o formato e habilite ‘Exibir ícone de arquivo nas miniaturas’.\n\nApós instalar, pressione F5 ou reabra a pasta. Documentos sem prévia incorporada usam uma miniatura textual quando disponível. Arquivos protegidos, inválidos ou que excedam os limites ficam com o ícone normal. Provedores de miniaturas já registrados são preservados.","Miniaturas do Windows"));
  Item("Abrir arquivo…",()=>OpenDialog(this,new()));
  Item("Abrir música…",()=>OpenAudio(this,new()));
  Item("Abrir link de vídeo…",()=>OpenLink(this,new()));
  if(internetSource is string address)
  {
   Item("Reabrir link",async()=>await OpenInternetAsync(address,internetMode));Item("Abrir como mídia direta / live",async()=>await OpenInternetAsync(address,1));Item("Abrir página da plataforma",async()=>await OpenInternetAsync(address,2));Item("Copiar link",()=>Clipboard.SetText(address));
   var ads=new MenuItem{Header="Reduzir anúncios de rede (não remove todos)",IsCheckable=true,IsChecked=store.Settings.BlockNetworkAds};ads.Click+=async(_,_)=>{store.Settings.BlockNetworkAds=ads.IsChecked;store.Save();if(viewer is InternetVideoViewer)await OpenInternetAsync(address,internetMode);};menu.Items.Add(ads);
  }
  if(current!=null)Item("Recarregar arquivo",async()=>await OpenAsync(current));
  if(viewer is OfficeWorkspace workspace){Item("Salvar cópia Office…",()=>_=workspace.SaveAsAsync());}
  if(viewer is TextEditorViewer editor){Item("Salvar texto/código",()=>_=editor.SaveAsync());Item("Salvar texto/código como…",()=>_=editor.SaveAsync(true));}
  if(current!=null&&Path.GetExtension(current).Equals(".csv",StringComparison.OrdinalIgnoreCase))Item("Editar CSV como texto…",()=>OpenTextEditor(current));
  if(viewer is PdfViewer nativePdf)Item("Leitor PDF completo (WebView2)",()=>ShowPdfBrowser(nativePdf.SourcePath));
  if(current!=null&&FileKinds.Kind(current)=="PDFs"&&viewer is BrowserViewer)Item("Leitor alternativo de PDF",()=>ShowNativePdf(current));
  if(current!=null&&System.IO.Path.GetExtension(current).Equals(".webp",StringComparison.OrdinalIgnoreCase))Item("Leitor alternativo de WebP",()=>ShowImageBrowser(current));
  if(current!=null&&FileKinds.Kind(current)=="PDFs")Item("Imprimir PDF…",()=>Print(sender,new RoutedEventArgs()));
  if(current!=null&&IsEditableOffice(current))Item("Editar no RPM Viewer…",EditOffice);
  if(current!=null&&FileKinds.Kind(current)=="Planilhas")
  {Item("Imprimir visualização…",async()=>await SheetPagesAsync());if(viewer is PdfViewer)Item("Voltar à grade de células",async()=>await OpenAsync(current));}
  if(current!=null&&FileKinds.Kind(current)=="Imagens")
  {
   var viewMenu=new MenuItem{Header="Exibição da imagem"};
   foreach(var choice in new[]{("Ajustar · imagem inteira","fit"),("Preencher · permite recorte","fill"),("Tamanho original · 100%","original"),("Girar à direita","rotate"),("Girar à esquerda","rotateleft")})
   {var command=choice.Item2;var item=new MenuItem{Header=choice.Item1};item.Click+=async(_,_)=>await ImageCommand(command);viewMenu.Items.Add(item);}
   menu.Items.Add(viewMenu);
  }
  Item("Abrir pasta…",async()=>{var d=new OpenFolderDialog{Title="Escolha uma pasta"};if(d.ShowDialog()!=true)return;var first=await Task.Run(()=>FileNavigation.ReadFolder(d.FolderName,false,CancellationToken.None).FirstOrDefault());if(first==null)MessageBox.Show("Nenhum arquivo compatível nesta pasta.","RPM Viewer");else{SetSlides(false);await OpenAsync(first);}});
  Item("Copiar caminho",()=>Clipboard.SetText(current!),current!=null);
  Item("Abrir localização",()=>{var process=new ProcessStartInfo("explorer.exe"){UseShellExecute=true};process.ArgumentList.Add("/select,"+current);Process.Start(process);},current!=null);
  Item("Detalhes do arquivo",()=>{var f=new FileInfo(current!);MessageBox.Show($"{f.FullName}\n\n{f.Length:N0} bytes\nModificado em {f.LastWriteTime:g}","Detalhes");},current!=null);
  menu.Items.Add(new Separator());Item("Limpar histórico de recentes",()=>{store.Settings.Recent.Clear();store.Save();RefreshRecent();});Item("Definir como aplicativo padrão…",()=>{if(LibraryStore.IsPortable){MessageBox.Show("Na versão portátil, clique com o botão direito no arquivo > Abrir com > Escolher outro aplicativo > Procurar neste computador e selecione RPMViewer.exe nesta pasta. Marque Sempre para a extensão desejada.","Aplicativo padrão portátil");return;}MessageBox.Show("Na tela Aplicativos padrão do Windows, procure RPM Viewer e escolha os formatos desejados.\n\nVocê também pode clicar com o botão direito em um arquivo > Abrir com > Escolher outro aplicativo > RPM Viewer > Sempre.","Abrir arquivos com RPM Viewer");Process.Start(new ProcessStartInfo("ms-settings:defaultapps"){UseShellExecute=true});});
  Item("Limpar cache",()=>{if(viewer!=null){MessageBox.Show("Feche o arquivo antes de limpar o cache.","RPM Viewer");return;}store.TrimCache(true);ImageMemoryCache.Clear();Status.Text="Cache limpo.";});
  Item("Fechar arquivo",CloseFile,viewer!=null||current!=null);
  Item("Sobre o RPM Viewer",()=>MessageBox.Show("RPM Viewer 0.10.1\nEditores básicos offline próprios para DOCX, XLSX e PPTX. Sem LibreOffice, Microsoft Office ou serviços Google.\n\nLayout aproximado; fórmulas sem recálculo; salvamento em cópia. DOC/XLS/PPT e OpenDocument ainda não têm edição neste mecanismo.\nInterface e instalação pendentes de teste no Windows.","RPM Viewer"));
  menu.PlacementTarget=(Button)sender;menu.IsOpen=true;
 }

 void EditSpreadsheet()
 {
  EditOffice();
 }
 static bool IsEditableOffice(string path)=>LocalOfficeDocument.Supports(path);
 void EditOfficeClick(object sender,RoutedEventArgs e)=>EditOffice();
 async void EditOffice()
 {
  if(current!=null&&IsEditableOffice(current))await OpenAsync(current,true);
 }
 void ShowNativePdf(string path)
 {
  if(current==null||pending==null)return;DisposeViewer();PrintButton.IsEnabled=false;long operation=request;
  var pdf=new PdfViewer(path,store,pending.Token);pdf.Ready+=()=>{if(operation==request)PrintButton.IsEnabled=true;};viewer=pdf;ViewerHost.Content=pdf;
 }
 async Task SheetPagesAsync(bool printAfterLoad=false)
 {
  if(viewer is OfficeWorkspace office)await office.PrintAsync();
  else MessageBox.Show(this,"A impressão deste modo de leitura não está disponível. DOCX, XLSX e PPTX possuem impressão aproximada no editor offline.","Impressão local");
 }
 void ShowPdfBrowser(string path)
 {
  long operation=++request;pending?.Cancel();var cancellation=new CancellationTokenSource();pending=cancellation;DisposeViewer();var browser=new BrowserViewer(path,cancellation.Token);browser.Ready+=()=>{if(operation==request)PrintButton.IsEnabled=true;};browser.Shortcut+=HandleBrowserKey;viewer=browser;ViewerHost.Content=browser;
 }
 void CloseFile(){if(!CanLeaveViewer())return;request++;SetSlides(false);pending?.Cancel();DisposeViewer();if(fullscreen)SetFullscreen(false);current=null;internetSource=null;SetDisplayMode(false);if(Welcome.Parent is ScrollViewer previousHost)previousHost.Content=null;ViewerHost.Content=new ScrollViewer{Content=Welcome,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};RefreshRecent();Title="RPM Viewer";FileTitle.Text="RPM Viewer";FileCount.Text="0/0";UpdateMediaInformation();SetImageControls(false);PrintButton.IsEnabled=false;ZoomLabel.Text="—";Status.Text="Abra um arquivo para começar";Status.ToolTip=null;}
 void OpenTextEditor(string path)
 {
  if(!CanLeaveViewer())return;
  request++;pending?.Cancel();pending=new CancellationTokenSource();DisposeViewer();
  var editor=new TextEditorViewer(path,pending.Token,store);viewer=editor;ViewerHost.Content=editor;PrintButton.IsEnabled=true;
  editor.PathChanged+=saved=>{current=saved;FileTitle.Text=Path.GetFileName(saved);FileTitle.ToolTip=saved;Title=Path.GetFileName(saved)+" — RPM Viewer";store.MarkRecent(saved);};
 }
 async void OpenLink(object sender,RoutedEventArgs e)
 {
  var dialog=new Window{Title="Abrir vídeo da Internet",Width=600,MinWidth=380,SizeToContent=SizeToContent.Height,ResizeMode=ResizeMode.CanResize,WindowStartupLocation=WindowStartupLocation.CenterOwner,Owner=this,ShowInTaskbar=false};
  var panel=new StackPanel{Margin=new Thickness(22)};var field=new TextBox{MinWidth=280,Margin=new Thickness(0,12,0,14),ToolTip="Cole um endereço HTTP ou HTTPS"};
  panel.Children.Add(new TextBlock{Text="Cole um link de vídeo",FontSize=21,Margin=new Thickness(0,0,0,8)});
  panel.Children.Add(new TextBlock{Text="Lives públicas e links diretos (HLS/DASH), YouTube, Vimeo ou páginas de outras plataformas. O filtro reduz anúncios de rede, mas não garante reprodução sem anúncios. Login, DRM e restrições podem impedir a reprodução.",TextWrapping=TextWrapping.Wrap,Opacity=.7});panel.Children.Add(field);
  var mode=new ComboBox{Margin=new Thickness(0,0,0,12),ToolTip="Escolha o mecanismo de reprodução"};foreach(var choice in new[]{"Automático","Mídia direta / live HLS ou DASH","Página da plataforma"})mode.Items.Add(choice);mode.SelectedIndex=0;panel.Children.Add(mode);
  var actions=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Right};var cancel=new Button{Content="Cancelar",IsCancel=true,Margin=new Thickness(4)};var open=new Button{Content="Reproduzir",IsDefault=true,Margin=new Thickness(4)};
  open.Click+=(_,_)=>{if(!InternetMedia.TryParse(field.Text,out _)){MessageBox.Show(dialog,"Informe um endereço HTTP/HTTPS válido. Para YouTube/Vimeo, use o link de um vídeo.","Link inválido");return;}dialog.DialogResult=true;};actions.Children.Add(cancel);actions.Children.Add(open);panel.Children.Add(actions);dialog.Content=panel;dialog.Loaded+=(_,_)=>field.Focus();
  if(dialog.ShowDialog()==true)await OpenInternetAsync(field.Text,mode.SelectedIndex);
 }
 async Task OpenInternetAsync(string url,int mode=0)
 {
  if(closing||!InternetMedia.TryParse(url,out var media)||media==null)return;
  if(!CanLeaveViewer())return;
  request++;SetSlides(false);pending?.Cancel();pending=new CancellationTokenSource();DisposeViewer();mediaFacts="";current=null;internetSource=media.Url.AbsoluteUri;internetMode=mode;
  SetDisplayMode(true);FileTitle.Text=media.DisplayName;FileTitle.ToolTip=media.Provider+" · "+media.Url.Host;Title=media.DisplayName+" — RPM Viewer";
  FileCount.Text="Internet";UpdateMediaInformation();neighbors=Array.Empty<string>();index=-1;SetImageControls(false);PrintButton.IsEnabled=false;ZoomLabel.Text="—";Status.Text="Reproduzindo da Internet";Status.ToolTip=media.Url.Host;
  if(mode==2||(mode==0&&(media.Embedded||!OnlinePlayback.IsDirect(media.Url))))
  {var browser=new InternetVideoViewer(media,pending.Token,mode==2||!media.Embedded,store.Settings.BlockNetworkAds);browser.FullscreenChanged+=SetFullscreen;browser.Shortcut+=HandleBrowserKey;viewer=browser;}
  else
  {var video=new VideoViewer(media.Url.AbsoluteUri,store,pending.Token,true);video.MediaDetailsChanged+=facts=>{if(ReferenceEquals(viewer,video)){mediaFacts=facts;UpdateMediaInformation();}};video.ReconnectRequested+=async()=>await OpenInternetAsync(media.Url.AbsoluteUri,1);video.FullscreenRequested+=()=>SetFullscreen(!fullscreen);viewer=video;}
  ViewerHost.Content=viewer;UpdateViewerChrome();await Task.CompletedTask;
 }
 void DragFilesOver(object sender,DragEventArgs e)
 {
  bool accepted=e.Data.GetDataPresent(DataFormats.FileDrop)||DroppedLink.TryRead(e.Data,out _);
  if(!accepted){e.Handled=false;return;}e.Effects=DragDropEffects.Copy;e.Handled=true;
 }
 async void DropFiles(object sender,DragEventArgs e)
 {
  if(!e.Data.GetDataPresent(DataFormats.FileDrop)&&!DroppedLink.TryRead(e.Data,out _)){e.Handled=false;return;}
  e.Handled=true;
  try
  {
   if(e.Data.GetDataPresent(DataFormats.FileDrop)&&e.Data.GetData(DataFormats.FileDrop) is string[] paths&&paths.Length>0)
   {
    var path=paths[0];if(File.Exists(path)&&DroppedLink.TryShortcut(path,out var shortcut)&&shortcut!=null){await OpenInternetAsync(shortcut.Url.AbsoluteUri);return;}
    if(Directory.Exists(path)){var first=await Task.Run(()=>FileNavigation.ReadFolder(path,false,CancellationToken.None).FirstOrDefault());if(first==null){MessageBox.Show(this,"Nenhum arquivo compatível na pasta.","RPM Viewer");return;}path=first;}
    await OpenAsync(path);return;
   }
   if(DroppedLink.TryRead(e.Data,out var link)&&link!=null){await OpenInternetAsync(link.Url.AbsoluteUri);return;}
   MessageBox.Show(this,"Arraste um arquivo, uma pasta ou um link HTTP/HTTPS de vídeo.","Conteúdo não reconhecido");
  }
  catch(Exception ex)when(ex is System.IO.IOException or UnauthorizedAccessException or ArgumentException){MessageBox.Show(this,ex.Message,"Não foi possível abrir o conteúdo");}
 }
 void ShowImageBrowser(string path)
 {
  if(!CanLeaveViewer())return;request++;pending?.Cancel();pending=new CancellationTokenSource();DisposeViewer();PrintButton.IsEnabled=false;SetImageControls(false);ZoomLabel.Text="—";Status.Text="Carregando leitor alternativo…";var browser=new BrowserViewer(path,pending.Token);
  browser.Ready+=()=>{PrintButton.IsEnabled=true;SetImageControls(true);};browser.ImageStateChanged+=(w,h,z)=>{ZoomLabel.Text=z+"%";Status.Text=w+"×"+h;SetMediaFacts($"{w} × {h}");};browser.NavigateImage+=async d=>await MoveAsync(d);browser.ToggleSlides+=()=>SetSlides(!slides.IsEnabled);browser.Shortcut+=HandleBrowserKey;viewer=browser;ViewerHost.Content=browser;
 }
 void DragTitle(object sender,MouseButtonEventArgs e){if(e.OriginalSource is FrameworkElement source&&FindButton(source)!=null)return;if(e.ClickCount==2)MaximizeWindow(sender,e);else if(e.LeftButton==MouseButtonState.Pressed)DragMove();}
 static Button? FindButton(DependencyObject child){for(DependencyObject? p=child;p!=null;p=System.Windows.Media.VisualTreeHelper.GetParent(p))if(p is Button b)return b;return null;}
 void UpdateCaptionGlyphs(){var data=Geometry.Parse(WindowState==WindowState.Maximized?"M0 3H7V10H0Z M3 0H10V7":"M1 1H9V9H1Z");HomeMaximizeGlyph.Data=data;DisplayMaximizeGlyph.Data=data;}
 void MinimizeWindow(object sender,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
 void MaximizeWindow(object sender,RoutedEventArgs e){if(fullscreen)SetFullscreen(false);WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;}
 void CloseWindow(object sender,RoutedEventArgs e)=>RequestClose();
 void RequestClose(){if(!closing&&!checkingClose)Close();}
 void ToggleFullscreen(object sender,RoutedEventArgs e)=>SetFullscreen(!fullscreen);
 void SetFullscreen(bool enabled){if(fullscreen==enabled)return;if(enabled){savedState=WindowState;WindowState=WindowState.Maximized;}else WindowState=savedState;fullscreen=enabled;UpdateViewerChrome();}
 void HandleBrowserKey(string key){if(key=="fullscreen")SetFullscreen(!fullscreen);if(key=="escape"&&fullscreen)SetFullscreen(false);if(key=="open")OpenDialog(this,new());if(key=="close")CloseFile();if(key=="link")OpenLink(this,new());if(key=="find")SearchContent();}
 void SearchContent()
 {
  switch(viewer){case TextEditorViewer text:text.FocusSearch();break;case PdfViewer pdf:pdf.FocusSearch();break;case SheetViewer sheet:sheet.FocusSearch();break;case StyledSheetViewer sheet:sheet.FocusSearch();break;case OfficeWorkspace office:office.Find();break;default:Status.Text="Este visualizador não oferece pesquisa no conteúdo. Em páginas/players e no leitor PDF do navegador, use Ctrl+F quando disponível.";break;}
 }
 internal void MediaKeys(object sender,KeyEventArgs e)
 {if(e.Key==Key.System&&e.SystemKey==Key.F4){e.Handled=true;RequestClose();}else Keys(sender,e);}
 async void Keys(object sender,KeyEventArgs e)
 {
  var ctrl=Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
  if(e.Key==Key.F11){SetFullscreen(!fullscreen);e.Handled=true;return;}
  if(e.Key==Key.Escape){if(fullscreen){SetFullscreen(false);e.Handled=true;}else if(slides.IsEnabled){SetSlides(false);e.Handled=true;}return;}
  if(ctrl&&e.Key==Key.N){NewWindow();e.Handled=true;return;}
  if(ctrl&&e.Key==Key.O){OpenDialog(this,new());e.Handled=true;return;}
  if(ctrl&&e.Key==Key.L){if(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))OpenLink(this,new());else SearchContent();e.Handled=true;return;}
  if(ctrl&&e.Key==Key.W){CloseFile();e.Handled=true;return;}
  if(viewer is OfficeWorkspace office)
  {
   if(ctrl&&e.Key==Key.S){e.Handled=true;if(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))await office.SaveAsAsync();else await office.SaveAsync();return;}
   if(ctrl&&e.Key==Key.P){e.Handled=true;await office.PrintAsync();return;}
   if(ctrl&&e.Key==Key.F){office.Find();e.Handled=true;return;}
   return;
  }
  if(viewer is TextEditorViewer textEditor)
  {
   if(ctrl&&e.Key==Key.S){e.Handled=true;await textEditor.SaveAsync(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift));return;}
   if(ctrl&&e.Key==Key.F){textEditor.FocusSearch();e.Handled=true;return;}
   if(ctrl&&e.Key==Key.P){textEditor.Print();e.Handled=true;return;}
   return;
  }
  if(ctrl&&e.Key==Key.P&&PrintButton.IsEnabled){Print(this,new RoutedEventArgs());e.Handled=true;return;}
  if(Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)&&current!=null&&(FileKinds.Kind(current) is "Imagens" or "Vídeos" or "Áudios")&&(e.Key is Key.Left or Key.Right)){await MoveAsync(e.Key==Key.Left?-1:1);e.Handled=true;return;}
  if(ctrl&&e.Key==Key.F&&viewer is SheetViewer sheet){sheet.FocusSearch();e.Handled=true;return;}
  if(ctrl&&e.Key==Key.F&&viewer is StyledSheetViewer styled){styled.FocusSearch();e.Handled=true;return;}
  if(ctrl&&e.Key==Key.F&&viewer is PdfViewer pdf){pdf.FocusSearch();e.Handled=true;return;}
  if(ctrl&&(e.Key is Key.D0 or Key.NumPad0)&&current!=null&&FileKinds.Kind(current)=="Imagens"&&Keyboard.FocusedElement is not System.Windows.Controls.Primitives.TextBoxBase and not ComboBox){await ImageCommand("fit");e.Handled=true;return;}
  if(ctrl&&(e.Key is Key.D0 or Key.NumPad0)&&viewer is VideoViewer resetVideo&&Keyboard.FocusedElement is not System.Windows.Controls.Primitives.TextBoxBase and not ComboBox){resetVideo.ResetZoom();e.Handled=true;return;}
  if(Keyboard.FocusedElement is System.Windows.Controls.Primitives.TextBoxBase or Slider or ComboBox)return;
  if(viewer is VideoViewer video){if(ctrl&&(e.Key is Key.D0 or Key.NumPad0)){video.ResetZoom();e.Handled=true;return;}if(!ctrl&&(Keyboard.Modifiers is ModifierKeys.None or ModifierKeys.Shift)&&(e.Key is Key.Up or Key.Down)){video.AdjustVolume((e.Key==Key.Up?1:-1)*(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)?1:.1));e.Handled=true;return;}if(e.Key==Key.Space){video.Toggle();e.Handled=true;return;}if(e.Key is Key.Left or Key.Right){video.SeekRelative(e.Key==Key.Left?-10:10);e.Handled=true;return;}}
  if(viewer is SheetViewer or StyledSheetViewer or PdfViewer)return;
  if(viewer is BrowserViewer&&current!=null&&FileKinds.Kind(current)!="Imagens")return;
  if(viewer is InternetVideoViewer)return;
  if(e.Key==Key.Left){await MoveAsync(-1);e.Handled=true;}if(e.Key==Key.Right){await MoveAsync(1);e.Handled=true;}
 }
}
