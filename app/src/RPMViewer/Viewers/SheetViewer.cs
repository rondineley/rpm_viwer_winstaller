using System.Collections;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ExcelDataReader;
using RPMViewer.Services;
namespace RPMViewer.Viewers;
// Rows are spooled to disk. UI virtualization does not retain the entire workbook in RAM.
public sealed record CellRow(SheetRows Owner,int Index,string[] Values)
{ public string this[int column] => column < Values.Length ? Values[column] : ""; }
public sealed class SheetRows : IList, IDisposable
{
 readonly string path;readonly List<long> offsets=new();readonly Dictionary<int,CellRow> cache=new(); readonly object gate=new();
 public SheetRows(string path){this.path=path;}
 public void Append(string[] row,FileStream stream){offsets.Add(stream.Position);var bytes=Encoding.UTF8.GetBytes(JsonSerializer.Serialize(row)+"\n");stream.Write(bytes);}
 public object? this[int index] {get{lock(gate){if(cache.TryGetValue(index,out var row))return row;using var stream=File.OpenRead(path);stream.Seek(offsets[index],SeekOrigin.Begin);using var reader=new StreamReader(stream,Encoding.UTF8);var values=JsonSerializer.Deserialize<string[]>(reader.ReadLine()!)!;row=new CellRow(this,index,values);if(cache.Count>=256)cache.Clear();cache[index]=row;return row;}}set=>throw new NotSupportedException();}
 public int Count=>offsets.Count;public bool IsReadOnly=>true;public bool IsFixedSize=>true;public bool IsSynchronized=>false;public object SyncRoot=>this;
 public IEnumerator GetEnumerator(){for(int i=0;i<Count;i++)yield return this[i]!;}
 public int IndexOf(object? value)=>value is CellRow row && ReferenceEquals(row.Owner,this)?row.Index:-1;
 public bool Contains(object? value)=>IndexOf(value)>=0;public void CopyTo(Array array,int index){foreach(var row in this)array.SetValue(row,index++);}
 public int Add(object? value)=>throw new NotSupportedException();public void Clear()=>throw new NotSupportedException();public void Insert(int i,object? v)=>throw new NotSupportedException();public void Remove(object? v)=>throw new NotSupportedException();public void RemoveAt(int i)=>throw new NotSupportedException();
 public void Dispose(){lock(gate)cache.Clear();try{File.Delete(path);}catch(IOException){}}
}
public sealed class SheetViewer : UserControl, IDisposable
{
 record Sheet(string Name,int Columns,SheetRows Rows);
 readonly TabControl tabs=new();readonly TextBlock status=new(){Margin=new Thickness(8)};readonly TextBox search=new(){Width=220,ToolTip="Pesquisar células"};
 readonly string path;readonly CancellationTokenSource cancel;readonly List<Sheet> sheets=new();bool disposed;int nextRow;
 public SheetViewer(string path,CancellationToken token)
 {
  this.path=path;cancel=CancellationTokenSource.CreateLinkedTokenSource(token);
  var root=new DockPanel();var tools=new WrapPanel();DockPanel.SetDock(tools,Dock.Top);root.Children.Add(tools);root.Children.Add(tabs);Content=root;
  tools.Children.Add(search);var find=new Button{Content="Localizar próximo"};find.Click+=async(_,_)=>await FindAsync();tools.Children.Add(find);tools.Children.Add(status);search.TextChanged+=(_,_)=>nextRow=0;
  tabs.SelectionChanged+=(_,_)=>nextRow=0;Loaded+=Load;
 }
 async void Load(object sender,RoutedEventArgs e)
 {
  Loaded-=Load;
  char separator=';';int codePage=65001;
  if(System.IO.Path.GetExtension(path).Equals(".csv",StringComparison.OrdinalIgnoreCase))
  {
   var dialog=new Window{Title="Importar CSV",Width=420,MinWidth=340,SizeToContent=SizeToContent.Height,MaxHeight=560,Owner=Window.GetWindow(this),WindowStartupLocation=WindowStartupLocation.CenterOwner};var panel=new StackPanel{Margin=new Thickness(18)};
   var separators=new ComboBox{ItemsSource=new[]{"Ponto e vírgula (;)","Vírgula (,)","Tabulação","Barra (|)"},SelectedIndex=0,Margin=new Thickness(4)};
   var encoding=new ComboBox{ItemsSource=new[]{"UTF-8","Windows-1252","UTF-16"},SelectedIndex=0,Margin=new Thickness(4)};
   panel.Children.Add(new TextBlock{Text="Separador e codificação do arquivo"});panel.Children.Add(separators);panel.Children.Add(encoding);var ok=new Button{Content="Abrir"};ok.Click+=(_,_)=>dialog.DialogResult=true;panel.Children.Add(ok);dialog.Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
   if(dialog.ShowDialog()!=true){status.Text="Importação cancelada";return;}separator=new[]{';',',','\t','|'}[separators.SelectedIndex];codePage=new[]{65001,1252,1200}[encoding.SelectedIndex];
  }
  status.Text="Lendo células… (valores armazenados; sem recálculo)";
  try
  {
   var result=await Task.Run(()=>Read(separator,codePage,cancel.Token),cancel.Token);
   if(disposed){foreach(var s in result)s.Rows.Dispose();return;}
   sheets.AddRange(result);
   foreach(var s in sheets)
   {
    var grid=new DataGrid{Foreground=System.Windows.Media.Brushes.Gainsboro,Background=System.Windows.Media.Brushes.Black,RowBackground=System.Windows.Media.Brushes.Black,AlternatingRowBackground=(System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#09090C")!,GridLinesVisibility=DataGridGridLinesVisibility.None,IsReadOnly=true,AutoGenerateColumns=false,EnableRowVirtualization=true,EnableColumnVirtualization=true,SelectionUnit=DataGridSelectionUnit.CellOrRowHeader,SelectionMode=DataGridSelectionMode.Extended,ClipboardCopyMode=DataGridClipboardCopyMode.ExcludeHeader,CanUserAddRows=false,CanUserDeleteRows=false,ItemsSource=s.Rows,HeadersVisibility=DataGridHeadersVisibility.All};
    VirtualizingPanel.SetIsVirtualizing(grid,true);VirtualizingPanel.SetVirtualizationMode(grid,VirtualizationMode.Recycling);
    for(int c=0;c<s.Columns;c++)grid.Columns.Add(new DataGridTextColumn{Header=Column(c),Binding=new Binding($"[{c}]"),Width=120,CanUserSort=false});
    grid.LoadingRow+=(_,a)=>a.Row.Header=(a.Row.GetIndex()+1).ToString();tabs.Items.Add(new TabItem{Header=s.Name,Content=grid});
   }
   if(tabs.Items.Count>0)tabs.SelectedIndex=0;status.Text="Somente leitura · Ctrl+C copia · sem formatação e sem recálculo";
  }catch(OperationCanceledException){status.Text="Leitura cancelada";}catch(Exception ex){status.Text="Falha ao ler planilha: "+ex.Message;}
 }
 List<Sheet> Read(char separator,int codePage,CancellationToken token)
 {
  var result=new List<Sheet>();SheetRows? current=null;
  try
  {
   using var stream=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
   var config=new ExcelReaderConfiguration{FallbackEncoding=Encoding.GetEncoding(codePage),AutodetectSeparators=new[]{separator},AnalyzeInitialCsvRows=100};
   using var reader=System.IO.Path.GetExtension(path).Equals(".csv",StringComparison.OrdinalIgnoreCase)?ExcelReaderFactory.CreateCsvReader(stream,config):ExcelReaderFactory.CreateReader(stream,config);
   do
   {
    token.ThrowIfCancellationRequested();var temporary=System.IO.Path.Combine(LibraryStore.Root,Guid.NewGuid()+".rows");current=new SheetRows(temporary);int columns=reader.FieldCount;
    using(var output=File.Create(temporary))while(reader.Read()){token.ThrowIfCancellationRequested();var row=new string[reader.FieldCount];for(int i=0;i<row.Length;i++)row[i]=Convert.ToString(reader.GetValue(i),System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))??"";current.Append(row,output);}
    result.Add(new(reader.Name??"Planilha",columns,current));current=null;
   }while(reader.NextResult());return result;
  }catch{current?.Dispose();foreach(var s in result)s.Rows.Dispose();throw;}
 }
 static string Column(int n){var s="";for(n++;n>0;n=(n-1)/26)s=(char)('A'+(n-1)%26)+s;return s;}
 async Task FindAsync()
 {
  if(tabs.SelectedIndex<0||tabs.SelectedIndex>=sheets.Count||string.IsNullOrEmpty(search.Text))return;
  var sheet=sheets[tabs.SelectedIndex];var term=search.Text;var start=nextRow;
  status.Text="Pesquisando…";
  try
  {
   var found=await Task.Run(()=>{for(int i=start;i<sheet.Rows.Count;i++){cancel.Token.ThrowIfCancellationRequested();if(((CellRow)sheet.Rows[i]!).Values.Any(v=>v.Contains(term,StringComparison.CurrentCultureIgnoreCase)))return i;}return -1;},cancel.Token);
   if(disposed)return;
   if(found<0){nextRow=0;status.Text="Nenhuma outra ocorrência. Pesquise novamente para voltar ao início.";return;}
   nextRow=found+1;var grid=(DataGrid)((TabItem)tabs.SelectedItem).Content;grid.SelectedItem=sheet.Rows[found];grid.ScrollIntoView(grid.SelectedItem);status.Text=$"Encontrado na linha {found+1}";
  }catch(OperationCanceledException){}
 }
 ContentSearchDialog? contentSearch;
 public void FocusSearch()
 {
  if(contentSearch!=null){contentSearch.FocusQuery();return;}
  var dialog=new ContentSearchDialog(Window.GetWindow(this),search.Text,async term=>{search.Text=term;await FindAsync();return status.Text;});contentSearch=dialog;dialog.Closed+=(_,_)=>contentSearch=null;dialog.Show();
 }
 public void Dispose(){contentSearch?.Close();if(disposed)return;disposed=true;cancel.Cancel();foreach(var s in sheets)s.Rows.Dispose();}
}
