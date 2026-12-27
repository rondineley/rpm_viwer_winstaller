using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using RPMViewer.Services;
using Windows.Storage;
using Windows.Storage.Streams;
using NativeDocument=Windows.Data.Pdf.PdfDocument;
namespace RPMViewer.Viewers;

public sealed class PdfViewer : UserControl, IDisposable
{
 public sealed class PageModel : System.ComponentModel.INotifyPropertyChanged
 {
  public required PdfViewer Owner{get;init;}public int Index{get;init;}public double Ratio=1.414;double width=760;
  public double Width=>width;public double Height=>width*Ratio;
  public void Resize(double value){width=value;PropertyChanged?.Invoke(this,new(nameof(Width)));PropertyChanged?.Invoke(this,new(nameof(Height)));}
  public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
 }
 public sealed class PageView : Border
 {
  readonly Image image=new(){Stretch=Stretch.Uniform};long request;CancellationTokenSource? pending;
  public PageView(){Background=Brushes.White;Child=image;Loaded+=(_,_)=>Render();SizeChanged+=(_,_)=>Render();DataContextChanged+=(_,_)=>{image.Source=null;Render();};Unloaded+=(_,_)=>{request++;pending?.Cancel();image.Source=null;};}
  async void Render()
  {
   if(!IsLoaded||ActualWidth<1||DataContext is not PageModel page)return;var id=++request;pending?.Cancel();pending=CancellationTokenSource.CreateLinkedTokenSource(page.Owner.cancel.Token);
   try{var dpi=VisualTreeHelper.GetDpi(this);var bitmap=await page.Owner.BitmapAsync(page.Index,(int)Math.Clamp(ActualWidth*dpi.DpiScaleX,400,3200),pending.Token);if(id==request&&IsLoaded){Child=image;image.Source=bitmap;double ratio=(double)bitmap.PixelHeight/bitmap.PixelWidth;if(Math.Abs(ratio-page.Ratio)>.001){page.Ratio=ratio;page.Resize(page.Width);}}}
   catch(OperationCanceledException){}catch(Exception ex){if(id==request)Child=new TextBlock{Text="Falha nesta página: "+ex.Message,Foreground=UiColors.GreenBrush,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(20)};}
  }
 }
 readonly string path;readonly LibraryStore store;readonly CancellationTokenSource cancel;
 readonly ListBox pages=new(){BorderThickness=new Thickness(0),Background=Brushes.Black};
 readonly TextBox pageNumber=new(){Width=46,Text="1",Padding=new Thickness(6,2,6,2),Margin=new Thickness(2)},search=new(){Width=170,ToolTip="Pesquisar texto disponível",Padding=new Thickness(8,3,8,3)};
 readonly TextBlock total=new(){VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(4)},status=new(){VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(8,0,0,0)};
 readonly TextBox text=new(){IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Width=280,Visibility=Visibility.Collapsed};
 readonly Grid root=new();readonly SemaphoreSlim renderGate=new(2),textGate=new(1);
 readonly object cacheGate=new();readonly Dictionary<(int,int),BitmapSource> cache=new();readonly Queue<(int,int)> cacheOrder=new();long cacheBytes;
 NativeDocument? document;UglyToad.PdfPig.PdfDocument? textDocument;List<PageModel> models=new();bool disposed;string password="";int current;double zoom=1;bool fitWidth=true;
 public event Action? Ready;
 public string SourcePath=>path;
 public PdfViewer(string file,LibraryStore library,CancellationToken token)
 {
  path=file;store=library;cancel=CancellationTokenSource.CreateLinkedTokenSource(token);HorizontalContentAlignment=HorizontalAlignment.Stretch;VerticalContentAlignment=VerticalAlignment.Stretch;
  root.RowDefinitions.Add(new(){Height=GridLength.Auto});root.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});root.ColumnDefinitions.Add(new());root.ColumnDefinitions.Add(new(){Width=GridLength.Auto});
  var tools=new WrapPanel{Margin=new Thickness(8,3,8,3)};Grid.SetColumnSpan(tools,2);root.Children.Add(tools);
  void Add(string label,Action action){var button=new Button{Content=label,Padding=new Thickness(8,3,8,3),FontSize=11};button.Click+=(_,_)=>action();tools.Children.Add(button);}
  Add("‹",()=>Go(current-1));tools.Children.Add(pageNumber);tools.Children.Add(total);Add("›",()=>Go(current+1));
  pageNumber.PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Enter&&int.TryParse(pageNumber.Text,out var n)){Go(n-1);e.Handled=true;}};
  Add("−",()=>{fitWidth=false;zoom=Math.Max(.25,zoom/1.1);Resize();});Add("+",()=>{fitWidth=false;zoom=Math.Min(4,zoom*1.1);Resize();});Add("Ajustar largura",()=>{fitWidth=true;Resize();});
  tools.Children.Add(search);Add("Localizar",async()=>await FindAsync());Add("Texto",async()=>await ShowTextAsync());tools.Children.Add(status);
  var template=new DataTemplate(typeof(PageModel));var factory=new FrameworkElementFactory(typeof(PageView));factory.SetBinding(WidthProperty,new System.Windows.Data.Binding(nameof(PageModel.Width)));factory.SetBinding(HeightProperty,new System.Windows.Data.Binding(nameof(PageModel.Height)));template.VisualTree=factory;pages.ItemTemplate=template;
  var itemStyle=new Style(typeof(ListBoxItem));itemStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(0)));itemStyle.Setters.Add(new Setter(MarginProperty,new Thickness(0,8,0,8)));itemStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty,HorizontalAlignment.Center));itemStyle.Setters.Add(new Setter(Control.BackgroundProperty,Brushes.Transparent));pages.ItemContainerStyle=itemStyle;
  VirtualizingPanel.SetIsVirtualizing(pages,true);VirtualizingPanel.SetVirtualizationMode(pages,VirtualizationMode.Recycling);ScrollViewer.SetCanContentScroll(pages,true);VirtualizingPanel.SetScrollUnit(pages,ScrollUnit.Pixel);
  pages.AddHandler(ScrollViewer.ScrollChangedEvent,new ScrollChangedEventHandler((_,e)=>UpdateCurrent()));
  Grid.SetRow(pages,1);root.Children.Add(pages);Grid.SetRow(text,1);Grid.SetColumn(text,1);root.Children.Add(text);Content=root;
  SizeChanged+=(_,_)=>{if(fitWidth)Resize();};Loaded+=Load;
  PreviewKeyDown+=(_,e)=>{if(Keyboard.FocusedElement is TextBoxBase)return;if(e.Key==Key.Right){Go(current+1);e.Handled=true;}if(e.Key==Key.Left){Go(current-1);e.Handled=true;}};
 }
 async void Load(object sender,RoutedEventArgs e)
 {
  Loaded-=Load;
  try
  {
   status.Text="Abrindo PDF…";var file=await StorageFile.GetFileFromPathAsync(Path.GetFullPath(path)).AsTask(cancel.Token);
   while(true)
   {
    try{document=await NativeDocument.LoadFromFileAsync(file,password).AsTask(cancel.Token);break;}
    catch(Exception ex)when(ex.HResult==unchecked((int)0x8007052B))
    {var supplied=AskPassword();if(supplied==null){status.Text="Abertura cancelada.";return;}password=supplied;}
   }
   if(disposed)return;using var first=document.GetPage(0);double ratio=first.Size.Height/first.Size.Width;
   models=Enumerable.Range(0,(int)document.PageCount).Select(i=>new PageModel{Owner=this,Index=i,Ratio=ratio}).ToList();pages.ItemsSource=models;Resize();total.Text="/ "+document.PageCount;status.Text="";
   if(store.Settings.Positions.TryGetValue("pdf:"+path,out var last)&&last>=0&&last<models.Count)Go((int)last);Ready?.Invoke();
  }
  catch(OperationCanceledException){}catch(Exception ex){AppLog.Write("Falha no PDF nativo.",ex);status.Text="Não foi possível abrir o PDF: "+ex.Message;}
 }
 string? AskPassword()
 {
  var dialog=new Window{Title="Senha do PDF",Width=360,Height=175,ResizeMode=ResizeMode.NoResize,Owner=Window.GetWindow(this),WindowStartupLocation=WindowStartupLocation.CenterOwner};var panel=new StackPanel{Margin=new Thickness(18)};panel.Children.Add(new TextBlock{Text="Digite a senha para abrir o documento",Margin=new Thickness(0,0,0,10)});var box=new PasswordBox{Padding=new Thickness(8),Background=new SolidColorBrush(Color.FromRgb(16,16,20)),Foreground=UiColors.GreenBrush};panel.Children.Add(box);var button=new Button{Content="Abrir",IsDefault=true,HorizontalAlignment=HorizontalAlignment.Right};button.Click+=(_,_)=>dialog.DialogResult=true;panel.Children.Add(button);dialog.Content=panel;dialog.Loaded+=(_,_)=>box.Focus();return dialog.ShowDialog()==true?box.Password:null;
 }
 void Resize(){double width=fitWidth?Math.Max(240,ActualWidth-(text.Visibility==Visibility.Visible?310:40)):760*zoom;foreach(var model in models)model.Resize(width);}
 void Go(int index){if(models.Count==0)return;current=Math.Clamp(index,0,models.Count-1);pages.ScrollIntoView(models[current]);pageNumber.Text=(current+1).ToString();}
 void UpdateCurrent()
 {
  if(models.Count==0)return;
  foreach(var container in Containers(pages))
  {var point=container.TransformToAncestor(pages).Transform(new Point(0,0));if(point.Y+container.ActualHeight>20){int index=pages.ItemContainerGenerator.IndexFromContainer(container);if(index>=0){current=index;pageNumber.Text=(current+1).ToString();}break;}}
 }
 static IEnumerable<ListBoxItem> Containers(DependencyObject parent){for(int i=0;i<VisualTreeHelper.GetChildrenCount(parent);i++){var child=VisualTreeHelper.GetChild(parent,i);if(child is ListBoxItem item)yield return item;else foreach(var nested in Containers(child))yield return nested;}}
 internal async Task<BitmapSource> BitmapAsync(int index,int width,CancellationToken token)
 {
  var key=(index,width);lock(cacheGate)if(cache.TryGetValue(key,out var existing))return existing;
  await renderGate.WaitAsync(token).ConfigureAwait(false);
  try
  {
   token.ThrowIfCancellationRequested();var doc=document??throw new ObjectDisposedException(nameof(PdfViewer));using var page=doc.GetPage((uint)index);using var stream=new InMemoryRandomAccessStream();
   var options=new Windows.Data.Pdf.PdfPageRenderOptions{DestinationWidth=(uint)width,BackgroundColor=new Windows.UI.Color{A=255,R=255,G=255,B=255}};
   await page.RenderToStreamAsync(stream,options).AsTask(token).ConfigureAwait(false);stream.Seek(0);
   using var input=stream.AsStreamForRead();var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.StreamSource=input;bitmap.EndInit();bitmap.Freeze();
   lock(cacheGate)
   {
    long size=(long)bitmap.PixelWidth*bitmap.PixelHeight*4;
    while(cacheOrder.Count>0&&(cacheBytes+size>96*1024*1024||cache.Count>=12)){var old=cacheOrder.Dequeue();if(cache.Remove(old,out var removed))cacheBytes-=(long)removed.PixelWidth*removed.PixelHeight*4;}
    if(!cache.ContainsKey(key)){cache[key]=bitmap;cacheOrder.Enqueue(key);cacheBytes+=size;}
   }
   return bitmap;
  }
  finally{renderGate.Release();}
 }
 async Task<string> PageTextAsync(int index)
 {
  await textGate.WaitAsync(cancel.Token);
  try{return await Task.Run(()=>{cancel.Token.ThrowIfCancellationRequested();textDocument??=UglyToad.PdfPig.PdfDocument.Open(path,new UglyToad.PdfPig.ParsingOptions{Password=password});return UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor.ContentOrderTextExtractor.GetText(textDocument.GetPage(index+1));},cancel.Token);}
  finally{textGate.Release();}
 }
 string lastSearchTerm="";int lastSearchPage=-1,lastSearchOffset=-1;
 async Task FindAsync()
 {
  if(models.Count==0||string.IsNullOrWhiteSpace(search.Text))return;string term=search.Text;status.Text="Pesquisando…";bool hasText=false;
  try
  {
   for(int step=0;step<=models.Count;step++)
   {
    int index=(current+step)%models.Count;var value=await PageTextAsync(index);hasText|=!string.IsNullOrWhiteSpace(value);
    int from=step==0&&lastSearchPage==current&&lastSearchTerm.Equals(term,StringComparison.CurrentCultureIgnoreCase)?Math.Min(value.Length,lastSearchOffset+term.Length):0;
    int start=value.IndexOf(term,from,StringComparison.CurrentCultureIgnoreCase);
    if(start>=0){lastSearchPage=index;lastSearchOffset=start;lastSearchTerm=term;Go(index);text.Visibility=Visibility.Visible;text.IsInactiveSelectionHighlightEnabled=true;text.Text=value;Resize();text.Select(start,term.Length);text.ScrollToLine(text.GetLineIndexFromCharacterIndex(start));status.Text="Encontrado na página "+(index+1);return;}
   }
   status.Text=hasText?"Texto não encontrado.":"Sem texto extraível. Este leitor não faz OCR.";
  }
  catch(OperationCanceledException){}catch(Exception ex){status.Text="Pesquisa indisponível: "+ex.Message;}
 }
 async Task ShowTextAsync()
 {
  if(text.Visibility==Visibility.Visible){text.Visibility=Visibility.Collapsed;Resize();return;}
  try{string value=await PageTextAsync(current);if(string.IsNullOrWhiteSpace(value)){status.Text="Página sem texto extraível; sem OCR.";return;}text.Text=value;text.Visibility=Visibility.Visible;Resize();}catch(OperationCanceledException){}catch(Exception ex){status.Text="Texto indisponível: "+ex.Message;}
 }
 ContentSearchDialog? contentSearch;
 public void FocusSearch()
 {
  if(contentSearch!=null){contentSearch.FocusQuery();return;}
  var dialog=new ContentSearchDialog(Window.GetWindow(this),search.Text,async term=>{search.Text=term;await FindAsync();return status.Text;});contentSearch=dialog;dialog.Closed+=(_,_)=>contentSearch=null;dialog.Show();
 }
 public Task PrintAsync()
 {
  if(document==null||disposed)return Task.CompletedTask;var dialog=new PrintDialog{UserPageRangeEnabled=true};if(dialog.ShowDialog()==true)
  {int first=dialog.PageRangeSelection==PageRangeSelection.UserPages?Math.Clamp(dialog.PageRange.PageFrom-1,0,models.Count-1):0;int last=dialog.PageRangeSelection==PageRangeSelection.UserPages?Math.Clamp(dialog.PageRange.PageTo-1,first,models.Count-1):models.Count-1;dialog.PrintDocument(new Paginator(this,first,last,new Size(dialog.PrintableAreaWidth,dialog.PrintableAreaHeight)),Path.GetFileName(path));}
  return Task.CompletedTask;
 }
 sealed class Paginator(PdfViewer owner,int first,int last,Size size):DocumentPaginator
 {
  public override bool IsPageCountValid=>true;public override int PageCount=>last-first+1;public override Size PageSize{get;set;}=size;public override IDocumentPaginatorSource? Source=>null;
  public override DocumentPage GetPage(int number)
  {var bitmap=Task.Run(()=>owner.BitmapAsync(first+number,(int)(PageSize.Width*2),owner.cancel.Token)).GetAwaiter().GetResult();var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){double scale=Math.Min(PageSize.Width/bitmap.PixelWidth,PageSize.Height/bitmap.PixelHeight);var rect=new Rect((PageSize.Width-bitmap.PixelWidth*scale)/2,0,bitmap.PixelWidth*scale,bitmap.PixelHeight*scale);dc.DrawImage(bitmap,rect);}return new DocumentPage(visual,PageSize,new Rect(PageSize),new Rect(PageSize));}
 }
 public void Dispose()
 {contentSearch?.Close();
  if(disposed)return;disposed=true;cancel.Cancel();if(document!=null){store.Settings.Positions["pdf:"+path]=current;store.Save();}pages.ItemsSource=null;lock(cacheGate){cache.Clear();cacheOrder.Clear();cacheBytes=0;}document=null;
  _=Task.Run(async()=>{await textGate.WaitAsync();try{textDocument?.Dispose();textDocument=null;}finally{textGate.Release();}});
 }
}
