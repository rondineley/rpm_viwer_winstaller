using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace RPMViewer.Services;
internal sealed class FilmstripOverlay : IDisposable
{
 internal sealed class Entry : INotifyPropertyChanged
 {
  public string Path {get;}public string Name=>System.IO.Path.GetFileName(Path);public string Symbol=>FileKinds.Kind(Path)=="Vídeos"?"▶":"▧";
  BitmapSource? thumbnail;public BitmapSource? Thumbnail {get=>thumbnail;set{thumbnail=value;PropertyChanged?.Invoke(this,new(nameof(Thumbnail)));}}
  public Entry(string path){Path=path;}public event PropertyChangedEventHandler? PropertyChanged;
 }
 readonly ListBox list=new(){Background=Brushes.Transparent,BorderThickness=new Thickness(0),Padding=new Thickness(0),HorizontalContentAlignment=HorizontalAlignment.Stretch};
 readonly MediaFloatingPanel panel;readonly MainWindow owner;
 readonly Grid surface=new(){ClipToBounds=true};
 readonly TranslateTransform slide=new();
 readonly Border revealZone=new(){Height=10,VerticalAlignment=VerticalAlignment.Bottom,Background=new SolidColorBrush(Color.FromArgb(3,0,0,0)),ToolTip="Mostrar miniaturas"};
 readonly FilmstripVisibility visibility=new();readonly Stopwatch clock=Stopwatch.StartNew();
 readonly DispatcherTimer idle=new(){Interval=TimeSpan.FromMilliseconds(100)};
 bool collapsed;
 [StructLayout(LayoutKind.Sequential)] struct ScreenRect{public int Left,Top,Right,Bottom;}
 [StructLayout(LayoutKind.Sequential)] struct ScreenPoint{public int X,Y;}
 [DllImport("user32.dll")] static extern bool GetCursorPos(out ScreenPoint point);
 [DllImport("user32.dll")] static extern bool GetWindowRect(nint hwnd,out ScreenRect rect);
 [DllImport("user32.dll")] static extern nint GetForegroundWindow();
 [DllImport("user32.dll")] static extern nint GetAncestor(nint hwnd,uint flags);
 bool updating,closed,hidden=true;CancellationTokenSource cancel=new();
 public event Action<string>? Open;public event Action<int>? Move;
 public FilmstripOverlay(MainWindow owner)
 {
  this.owner=owner;
  var resources=new ResourceDictionary{Source=new Uri("/RPMViewer;component/Viewers/FilmstripResources.xaml",UriKind.Relative)};
  list.ItemTemplate=(DataTemplate)resources["Preview"];var tileStyle=(Style)resources["Tile"];
  tileStyle.Setters.Add(new EventSetter(FrameworkElement.LoadedEvent,new RoutedEventHandler(TileLoaded)));tileStyle.Setters.Add(new EventSetter(FrameworkElement.UnloadedEvent,new RoutedEventHandler(TileUnloaded)));list.ItemContainerStyle=tileStyle;
  var template=new ItemsPanelTemplate(new FrameworkElementFactory(typeof(VirtualizingStackPanel)));template.VisualTree.SetValue(VirtualizingStackPanel.OrientationProperty,Orientation.Horizontal);list.ItemsPanel=template;
  VirtualizingPanel.SetIsVirtualizing(list,true);VirtualizingPanel.SetVirtualizationMode(list,VirtualizationMode.Recycling);VirtualizingPanel.SetScrollUnit(list,ScrollUnit.Pixel);
  ScrollViewer.SetCanContentScroll(list,true);ScrollViewer.SetHorizontalScrollBarVisibility(list,ScrollBarVisibility.Hidden);ScrollViewer.SetVerticalScrollBarVisibility(list,ScrollBarVisibility.Disabled);
  list.SelectionChanged+=(_,_)=>{if(!updating&&list.SelectedItem is Entry entry)Open?.Invoke(entry.Path);};
  list.PreviewMouseWheel+=(_,e)=>{var scroll=FindScroll(list);if(scroll!=null)scroll.ScrollToHorizontalOffset(scroll.HorizontalOffset-e.Delta*.8);e.Handled=true;};
  list.RenderTransform=slide;surface.Children.Add(list);
  revealZone.Child=new Border{Width=64,Height=3,Background=UiColors.GreenBrush,Opacity=.45,CornerRadius=new CornerRadius(1.5),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Bottom};
  surface.Children.Add(revealZone);revealZone.Visibility=Visibility.Collapsed;
  surface.MouseEnter+=(_,_)=>Reveal();surface.PreviewMouseDown+=(_,_)=>Reveal();
  list.PreviewMouseWheel+=(_,_)=>Reveal();
  idle.Tick+=(_,_)=>{if(!hidden&&!closed)SetCollapsed(visibility.Tick(clock.Elapsed.TotalSeconds,PointerOver()));};
  panel=new MediaFloatingPanel(owner,surface,keys:(sender,e)=>{Reveal();if(e.Key is Key.Left or Key.Right){Move?.Invoke(e.Key==Key.Left?-1:1);e.Handled=true;}else owner.MediaKeys(sender,e);},clear:true);
 }
 readonly HashSet<ListBoxItem> attached=new();readonly Dictionary<ListBoxItem,Entry> loading=new();
 void TileLoaded(object sender,RoutedEventArgs e)
 {
  if(e.OriginalSource is not ListBoxItem tile)return;
  if(attached.Add(tile))tile.DataContextChanged+=(_,args)=>
  {
   if(args.OldValue is Entry old)old.Thumbnail=null;
   if(tile.IsLoaded&&args.NewValue is Entry next)_=LoadTileAsync(tile,next);
  };
  if(tile.DataContext is Entry entry)_=LoadTileAsync(tile,entry);
 }
 async Task LoadTileAsync(ListBoxItem tile,Entry entry)
 {
  if(closed||hidden||loading.TryGetValue(tile,out var active)&&ReferenceEquals(active,entry))return;
  loading[tile]=entry;var token=cancel.Token;
  try{var preview=await FilmstripThumbnails.GetAsync(entry.Path,token);if(!closed&&!token.IsCancellationRequested&&tile.IsLoaded&&ReferenceEquals(tile.DataContext,entry))entry.Thumbnail=preview;}
  catch(OperationCanceledException){}catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("Miniatura indisponível.",ex);}
  finally{if(loading.TryGetValue(tile,out var latest)&&ReferenceEquals(latest,entry))loading.Remove(tile);}
 }
 void TileUnloaded(object sender,RoutedEventArgs e){if(e.OriginalSource is ListBoxItem tile&&tile.DataContext is Entry entry)entry.Thumbnail=null;}
 public void SetFiles(IReadOnlyList<string> paths,string? current,bool force=false)
 {
  bool opening=hidden;force|=hidden;hidden=false;var previous=list.SelectedItem;updating=true;
  try
  {
   bool same=list.Items.Count==paths.Count&&list.Items.Cast<Entry>().Select(x=>x.Path).SequenceEqual(paths,StringComparer.OrdinalIgnoreCase);
   if(!same||force){cancel.Cancel();cancel.Dispose();cancel=new();list.ItemsSource=new ObservableCollection<Entry>(paths.Select(p=>new Entry(p)));}
   var selected=list.Items.Cast<Entry>().FirstOrDefault(x=>x.Path.Equals(current,StringComparison.OrdinalIgnoreCase));list.SelectedItem=selected;
   if(opening||previous is Entry before&&!string.Equals(before.Path,selected?.Path,StringComparison.OrdinalIgnoreCase))Reveal();
   if(!idle.IsEnabled)idle.Start();
   if(selected!=null&&(!same||force||!ReferenceEquals(previous,selected))){list.ScrollIntoView(selected);int index=list.Items.IndexOf(selected);list.Dispatcher.BeginInvoke(new Action(()=>{if(closed||!ReferenceEquals(list.SelectedItem,selected))return;var scroll=FindScroll(list);scroll?.ScrollToHorizontalOffset(Math.Max(0,index*72-list.ActualWidth/2+36));}));}
  }
  finally{updating=false;}
 }
 static ScrollViewer? FindScroll(DependencyObject parent)
 {if(parent is ScrollViewer found)return found;for(int i=0;i<VisualTreeHelper.GetChildrenCount(parent);i++){var result=FindScroll(VisualTreeHelper.GetChild(parent,i));if(result!=null)return result;}return null;}
 public void Place(FrameworkElement anchor)
 {
  if(closed)return;double width=Math.Min(520,Math.Max(1,anchor.ActualWidth-24));panel.Place(anchor,Math.Max(0,(anchor.ActualWidth-width)/2),Math.Max(0,anchor.ActualHeight-78),width,68);
 }
 bool PointerOver()
 {
  var main=new System.Windows.Interop.WindowInteropHelper(owner).Handle;var foreground=GetForegroundWindow();
  if(owner.WindowState==WindowState.Minimized||!owner.IsVisible||(foreground!=main&&GetAncestor(foreground,3)!=main)||!GetWindowRect(panel.Handle,out var rect)||!GetCursorPos(out var point))return false;
  int band=(int)Math.Ceiling(12*VisualTreeHelper.GetDpi(owner).DpiScaleY);
  return point.X>=rect.Left&&point.X<rect.Right&&point.Y>=(collapsed?rect.Bottom-band:rect.Top)&&point.Y<rect.Bottom+band;
 }
 void Reveal(){if(closed||hidden)return;visibility.Touch(clock.Elapsed.TotalSeconds);SetCollapsed(false);}
 void SetCollapsed(bool value)
 {
  if(collapsed==value)return;collapsed=value;revealZone.Visibility=value?Visibility.Visible:Visibility.Collapsed;
  var easing=new CubicEase{EasingMode=EasingMode.EaseInOut};var duration=TimeSpan.FromMilliseconds(180);
  slide.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(value?72:0,duration){EasingFunction=easing});
  list.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(value?.15:1,duration){EasingFunction=easing});
 }
 public void Hide(){if(hidden)return;hidden=true;idle.Stop();cancel.Cancel();panel.Hide();}
 public void Dispose(){if(closed)return;closed=true;idle.Stop();cancel.Cancel();cancel.Dispose();panel.Dispose();}
}
