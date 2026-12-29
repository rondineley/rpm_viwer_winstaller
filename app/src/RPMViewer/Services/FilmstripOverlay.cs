using System.Collections.ObjectModel;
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
  panel=new MediaFloatingPanel(owner,list,keys:(sender,e)=>{if(e.Key is Key.Left or Key.Right){Move?.Invoke(e.Key==Key.Left?-1:1);e.Handled=true;}else owner.MediaKeys(sender,e);},clear:true);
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
  force|=hidden;hidden=false;var previous=list.SelectedItem;updating=true;
  try
  {
   bool same=list.Items.Count==paths.Count&&list.Items.Cast<Entry>().Select(x=>x.Path).SequenceEqual(paths,StringComparer.OrdinalIgnoreCase);
   if(!same||force){cancel.Cancel();cancel.Dispose();cancel=new();list.ItemsSource=new ObservableCollection<Entry>(paths.Select(p=>new Entry(p)));}
   var selected=list.Items.Cast<Entry>().FirstOrDefault(x=>x.Path.Equals(current,StringComparison.OrdinalIgnoreCase));list.SelectedItem=selected;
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
 public void Hide(){if(hidden)return;hidden=true;cancel.Cancel();panel.Hide();}
 public void Dispose(){if(closed)return;closed=true;cancel.Cancel();cancel.Dispose();panel.Dispose();}
}
