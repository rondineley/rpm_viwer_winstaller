using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using RPMViewer.Services;
namespace RPMViewer.Viewers;
public sealed class StyledSheetViewer : UserControl,IDisposable
{
 readonly string path;readonly CancellationTokenSource cancel;readonly bool converted;StyledWorkbook? book;StyledSheet? sheet;bool disposed;double zoom=1;
 readonly GridSurface surface;readonly ScrollBar vertical=new(){Orientation=Orientation.Vertical,Width=14},horizontal=new(){Orientation=Orientation.Horizontal,Height=14};
 readonly Style tabStyle=CreateTabStyle();
 readonly TextBox search=new(){Width=180,Padding=new Thickness(8,3,8,3),ToolTip="Pesquisar valores armazenados"},formula=new(){IsReadOnly=true,Background=new SolidColorBrush(Color.FromRgb(16,16,20)),Foreground=UiColors.GreenBrush,BorderThickness=new Thickness(0),Padding=new Thickness(8,2,8,2)};
 readonly TextBlock address=new(){Text="A1",Width=65,Foreground=UiColors.GreenBrush,VerticalAlignment=VerticalAlignment.Center,TextAlignment=TextAlignment.Center},status=new(){VerticalAlignment=VerticalAlignment.Center,FontSize=11,Margin=new Thickness(10,0,0,0)};
 readonly StackPanel tabs=new(){Orientation=Orientation.Horizontal};int row,column,anchorRow,anchorColumn,nextSearch;
 public event Action? EditRequested;
 public StyledSheetViewer(string file,CancellationToken token,bool convertedFromXls=false)
 {
  status.MaxWidth=260;status.TextTrimming=TextTrimming.CharacterEllipsis;path=file;converted=convertedFromXls;cancel=CancellationTokenSource.CreateLinkedTokenSource(token);HorizontalContentAlignment=HorizontalAlignment.Stretch;VerticalContentAlignment=VerticalAlignment.Stretch;surface=new(this){Focusable=true};
  var root=new Grid();foreach(var h in new[]{GridLength.Auto,GridLength.Auto,new GridLength(1,GridUnitType.Star),GridLength.Auto})root.RowDefinitions.Add(new(){Height=h});
  var tools=new WrapPanel{Margin=new Thickness(8,3,8,3)};tools.Children.Add(search);var find=new Button{Content="Localizar",Padding=new Thickness(9,3,9,3),FontSize=11};find.Click+=async(_,_)=>await FindAsync();tools.Children.Add(find);
  var minus=new Button{Content="−",Padding=new Thickness(7,3,7,3)};minus.Click+=(_,_)=>SetZoom(zoom/1.1);tools.Children.Add(minus);var plus=new Button{Content="+",Padding=new Thickness(7,3,7,3)};plus.Click+=(_,_)=>SetZoom(zoom*1.1);tools.Children.Add(plus);tools.Children.Add(status);root.Children.Add(tools);
  var edit=new Button{Content="Editar no RPM",Padding=new Thickness(10,3,10,3),ToolTip="Abre o editor offline básico do RPM"};edit.Click+=(_,_)=>EditRequested?.Invoke();tools.Children.Insert(0,edit);
  var formulaBar=new DockPanel{Background=new SolidColorBrush(Color.FromRgb(16,16,20)),Height=30};formulaBar.Children.Add(address);formulaBar.Children.Add(new TextBlock{Text="fx",Foreground=UiColors.GreenBrush,Width=26,VerticalAlignment=VerticalAlignment.Center,FontStyle=FontStyles.Italic});formulaBar.Children.Add(formula);Grid.SetRow(formulaBar,1);root.Children.Add(formulaBar);
  var grid=new Grid{Background=Brushes.White};grid.RowDefinitions.Add(new());grid.RowDefinitions.Add(new(){Height=GridLength.Auto});grid.ColumnDefinitions.Add(new());grid.ColumnDefinitions.Add(new(){Width=GridLength.Auto});grid.Children.Add(surface);Grid.SetColumn(vertical,1);grid.Children.Add(vertical);Grid.SetRow(horizontal,1);grid.Children.Add(horizontal);Grid.SetRow(grid,2);root.Children.Add(grid);
  var tabScroll=new ScrollViewer{Content=tabs,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled,Background=new SolidColorBrush(Color.FromRgb(16,16,20))};Grid.SetRow(tabScroll,3);root.Children.Add(tabScroll);Content=root;
  vertical.ValueChanged+=(_,_)=>surface.InvalidateVisual();horizontal.ValueChanged+=(_,_)=>surface.InvalidateVisual();surface.SizeChanged+=(_,_)=>Bounds();
  surface.MouseWheel+=(_,e)=>{if(Keyboard.Modifiers.HasFlag(ModifierKeys.Control))SetZoom(zoom*(e.Delta>0?1.1:1/1.1));else vertical.Value=Math.Clamp(vertical.Value-e.Delta/120d*60,0,vertical.Maximum);e.Handled=true;};
  surface.MouseLeftButtonDown+=(_,e)=>{if(sheet==null)return;surface.Focus();var point=e.GetPosition(surface);row=At(sheet.RowTops,Math.Max(0,point.Y-24+vertical.Value)/zoom);column=At(sheet.ColumnTops,Math.Max(0,point.X-48+horizontal.Value)/zoom);anchorRow=row;anchorColumn=column;surface.CaptureMouse();UpdateSelection();e.Handled=true;};
  surface.MouseRightButtonDown+=(_,e)=>{if(sheet==null)return;var point=e.GetPosition(surface);row=At(sheet.RowTops,Math.Max(0,point.Y-24+vertical.Value)/zoom);column=At(sheet.ColumnTops,Math.Max(0,point.X-48+horizontal.Value)/zoom);anchorRow=row;anchorColumn=column;UpdateSelection();};
  var context=new ContextMenu();var copy=new MenuItem{Header="Copiar",InputGestureText="Ctrl+C"};copy.Click+=(_,_)=>Copy();context.Items.Add(copy);var openEditor=new MenuItem{Header="Editar planilha no RPM…"};openEditor.Click+=(_,_)=>EditRequested?.Invoke();context.Items.Add(openEditor);surface.ContextMenu=context;
  surface.MouseMove+=(_,e)=>{if(!surface.IsMouseCaptured||sheet==null)return;var p=e.GetPosition(surface);row=At(sheet.RowTops,Math.Max(0,p.Y-24+vertical.Value)/zoom);column=At(sheet.ColumnTops,Math.Max(0,p.X-48+horizontal.Value)/zoom);UpdateSelection();};surface.MouseLeftButtonUp+=(_,_)=>surface.ReleaseMouseCapture();
  surface.PreviewKeyDown+=(_,e)=>
  {
   if(sheet==null)return;
   if(Keyboard.Modifiers.HasFlag(ModifierKeys.Control)&&e.Key==Key.C){Copy();e.Handled=true;return;}
   int dr=e.Key==Key.Down?1:e.Key==Key.Up?-1:0,dc=e.Key==Key.Right?1:e.Key==Key.Left?-1:0;if(dr==0&&dc==0)return;
   row=Math.Clamp(row+dr,0,sheet.RowCount-1);column=Math.Clamp(column+dc,0,sheet.ColumnCount-1);if(!Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)){anchorRow=row;anchorColumn=column;}BringCell();UpdateSelection();e.Handled=true;
  };
  search.TextChanged+=(_,_)=>nextSearch=0;Loaded+=Load;
 }
 async void Load(object sender,RoutedEventArgs e)
 {
  Loaded-=Load;status.Text="Lendo células e formatação…";
  try
  {
   var loaded=await Task.Run(()=>StyledWorkbook.Open(path,cancel.Token),cancel.Token);if(disposed){loaded.Dispose();return;}book=loaded;
   foreach(var value in book.Sheets){var button=new Button{Style=tabStyle,Content=value.Name,Foreground=UiColors.GreenBrush,Background=Brushes.Transparent,Padding=new Thickness(16,7,16,7),Margin=new Thickness(0),Tag=value};button.Click+=(_,_)=>Select(value);tabs.Children.Add(button);}Select(book.Sheets[0]);
  }
  catch(OperationCanceledException){}catch(Exception ex){if(!disposed)status.Text="Não foi possível ler a planilha: "+ex.Message;AppLog.Write("Falha na planilha formatada.",ex);}
 }
 void Select(StyledSheet value)
 {
  sheet=value;row=column=anchorRow=anchorColumn=nextSearch=0;vertical.Value=horizontal.Value=0;Bounds();UpdateSelection();foreach(Button button in tabs.Children){bool selected=ReferenceEquals(button.Tag,value);button.Foreground=UiColors.GreenBrush;button.FontWeight=selected?FontWeights.SemiBold:FontWeights.Normal;button.Background=selected?new SolidColorBrush(Color.FromRgb(10,46,25)):Brushes.Transparent;}
  status.Text=converted?"Prévia convertida histórica · valores armazenados":book?.HasUnsupportedFeatures==true?"Somente leitura · recursos avançados podem diferir do Excel":"Somente leitura · valores armazenados · sem recálculo";
 }
 static int At(double[] positions,double offset){int lo=0,hi=positions.Length;while(lo<hi){int middle=(lo+hi)/2;if(positions[middle]<=offset)lo=middle+1;else hi=middle;}return Math.Clamp(lo-1,0,Math.Max(0,positions.Length-2));}
 void Bounds(){if(sheet==null)return;vertical.Maximum=Math.Max(0,sheet.RowTops[^1]*zoom-Math.Max(0,surface.ActualHeight-24));horizontal.Maximum=Math.Max(0,sheet.ColumnTops[^1]*zoom-Math.Max(0,surface.ActualWidth-48));vertical.ViewportSize=Math.Max(1,surface.ActualHeight-24);horizontal.ViewportSize=Math.Max(1,surface.ActualWidth-48);surface.InvalidateVisual();}
 void SetZoom(double value){zoom=Math.Clamp(value,.5,2.5);Bounds();UpdateSelection();}
 void BringCell(){if(sheet==null)return;double y=sheet.RowTops[row]*zoom,x=sheet.ColumnTops[column]*zoom;if(y<vertical.Value||y>vertical.Value+surface.ActualHeight-50)vertical.Value=Math.Clamp(y,0,vertical.Maximum);if(x<horizontal.Value||x>horizontal.Value+surface.ActualWidth-90)horizontal.Value=Math.Clamp(x,0,horizontal.Maximum);}
 void UpdateSelection(){if(sheet==null)return;address.Text=StyledWorkbook.ColumnName(column)+(row+1);var cell=sheet.Cell(row,column);formula.Text=cell.Formula??cell.Text;surface.InvalidateVisual();}
 void Copy()
 {
  if(sheet==null)return;int r0=Math.Min(row,anchorRow),r1=Math.Max(row,anchorRow),c0=Math.Min(column,anchorColumn),c1=Math.Max(column,anchorColumn);if((long)(r1-r0+1)*(c1-c0+1)>100000){status.Text="Selecione até 100 mil células por cópia.";return;}
  var result=new StringBuilder();for(int r=r0;r<=r1;r++){if(r>r0)result.AppendLine();var values=sheet.Read(r);for(int c=c0;c<=c1;c++){if(c>c0)result.Append('\t');string value=values.GetValueOrDefault(c)?.Text??"";result.Append(value.Contains('\t')||value.Contains('\n')?"\""+value.Replace("\"","\"\"")+"\"":value);}}
  Clipboard.SetText(result.ToString());status.Text="Células copiadas";
 }
 async Task FindAsync()
 {
  if(sheet==null||string.IsNullOrWhiteSpace(search.Text))return;var target=sheet;string term=search.Text;int start=nextSearch;status.Text="Pesquisando…";
  try
  {
   var found=await Task.Run(()=>{for(int r=start;r<target.RowCount;r++){cancel.Token.ThrowIfCancellationRequested();foreach(var cell in target.Read(r))if(cell.Value.Text.Contains(term,StringComparison.CurrentCultureIgnoreCase))return (r,cell.Key);}return(-1,-1);},cancel.Token);
   if(disposed||!ReferenceEquals(sheet,target))return;if(found.Item1<0){nextSearch=0;status.Text="Nenhuma outra ocorrência. Pesquise novamente para voltar ao início.";return;}row=anchorRow=found.Item1;column=anchorColumn=found.Item2;nextSearch=row+1;BringCell();UpdateSelection();status.Text="Encontrado em "+address.Text;
  }
  catch(OperationCanceledException){}catch(Exception ex){if(!disposed)status.Text="Pesquisa indisponível: "+ex.Message;}
 }
 ContentSearchDialog? contentSearch;
 public void FocusSearch()
 {
  if(contentSearch!=null){contentSearch.FocusQuery();return;}
  var dialog=new ContentSearchDialog(Window.GetWindow(this),search.Text,async term=>{search.Text=term;await FindAsync();return status.Text;});contentSearch=dialog;dialog.Closed+=(_,_)=>contentSearch=null;dialog.Show();
 }
 static Style CreateTabStyle()
 {
  var style=new Style(typeof(Button));var template=new ControlTemplate(typeof(Button));var border=new FrameworkElementFactory(typeof(Border)){Name="Face"};border.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});border.SetBinding(Border.PaddingProperty,new System.Windows.Data.Binding("Padding"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});var presenter=new FrameworkElementFactory(typeof(ContentPresenter));presenter.SetBinding(ContentPresenter.ContentProperty,new System.Windows.Data.Binding("Content"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});border.AppendChild(presenter);template.VisualTree=border;var hover=new Trigger{Property=IsMouseOverProperty,Value=true};hover.Setters.Add(new Setter(Border.BackgroundProperty,new SolidColorBrush(Color.FromRgb(225,237,229)),"Face"));template.Triggers.Add(hover);style.Setters.Add(new Setter(TemplateProperty,template));style.Setters.Add(new Setter(CursorProperty,Cursors.Hand));return style;
 }
 public void Dispose(){contentSearch?.Close();if(disposed)return;disposed=true;cancel.Cancel();surface.ReleaseMouseCapture();sheet=null;book?.Dispose();book=null;surface.InvalidateVisual();}
 sealed class GridSurface(StyledSheetViewer owner):FrameworkElement
 {
  readonly Dictionary<string,Brush> brushes=new();
  Brush Brush(string color){if(!brushes.TryGetValue(color,out var value)){value=(Brush)new BrushConverter().ConvertFromString(color)!;value.Freeze();brushes[color]=value;}return value;}
  protected override Size MeasureOverride(Size available)=>new(double.IsInfinity(available.Width)?0:available.Width,double.IsInfinity(available.Height)?0:available.Height);
  protected override void OnRender(DrawingContext dc)
  {
   dc.DrawRectangle(Brushes.White,null,new Rect(RenderSize));if(owner.disposed||owner.sheet is not {} sheet||owner.book is not {} book)return;
   double z=owner.zoom,xScroll=owner.horizontal.Value,yScroll=owner.vertical.Value;int r0=At(sheet.RowTops,yScroll/z),r1=At(sheet.RowTops,(yScroll+Math.Max(1,ActualHeight-24))/z),c0=At(sheet.ColumnTops,xScroll/z),c1=At(sheet.ColumnTops,(xScroll+Math.Max(1,ActualWidth-48))/z);double dpi=VisualTreeHelper.GetDpi(this).PixelsPerDip;
   var gridPen=new Pen(Brush("#DADADA"),.6);var visibleMerges=sheet.Merges.Where(m=>m.LastRow>=r0&&m.Row<=r1&&m.LastColumn>=c0&&m.Column<=c1).ToList();var drawn=new HashSet<SheetMerge>();
   dc.PushClip(new RectangleGeometry(new Rect(48,24,Math.Max(0,ActualWidth-48),Math.Max(0,ActualHeight-24))));
   for(int r=r0;r<=r1;r++)
   {
    if(sheet.RowTops[r+1]==sheet.RowTops[r])continue;var values=sheet.Read(r);
    for(int c=c0;c<=c1;c++)
    {
     if(sheet.ColumnTops[c+1]==sheet.ColumnTops[c])continue;int rr=r,cc=c,endRow=r+1,endColumn=c+1;var merge=visibleMerges.FirstOrDefault(m=>r>=m.Row&&r<=m.LastRow&&c>=m.Column&&c<=m.LastColumn);
     if(merge!=null){if(!drawn.Add(merge))continue;rr=merge.Row;cc=merge.Column;endRow=merge.LastRow+1;endColumn=merge.LastColumn+1;}
     var cell=rr==r?values.GetValueOrDefault(cc)??SheetCell.Empty:sheet.Cell(rr,cc);var style=book.Style(cell.Style);var rect=new Rect(48+sheet.ColumnTops[cc]*z-xScroll,24+sheet.RowTops[rr]*z-yScroll,(sheet.ColumnTops[endColumn]-sheet.ColumnTops[cc])*z,(sheet.RowTops[endRow]-sheet.RowTops[rr])*z);
     dc.DrawRectangle(Brush(style.Fill),gridPen,rect);
     void Border(SheetBorder border,Point a,Point b){if(border.Kind=="none")return;double width=border.Kind is "medium" or "mediumDashed"?2:border.Kind is "thick" or "double"?3:border.Kind=="hair"?.5:1;var pen=new Pen(Brush(border.Color),width*z);if(border.Kind.Contains("ashed",StringComparison.OrdinalIgnoreCase)||border.Kind=="dotted")pen.DashStyle=DashStyles.Dash;dc.DrawLine(pen,a,b);}
     Border(style.Left,rect.TopLeft,rect.BottomLeft);Border(style.Top,rect.TopLeft,rect.TopRight);Border(style.Right,rect.TopRight,rect.BottomRight);Border(style.Bottom,rect.BottomLeft,rect.BottomRight);
     if(cell.Text.Length==0||rect.Width<3||rect.Height<3)continue;
     dc.PushClip(new RectangleGeometry(rect));double padding=3*z,available=Math.Max(1,rect.Width-padding*2-style.Indent*8*z);
     var type=new Typeface(new FontFamily(style.Font.Name),style.Font.Italic?FontStyles.Italic:FontStyles.Normal,style.Font.Bold?FontWeights.Bold:FontWeights.Normal,FontStretches.Normal);
     var formatted=new FormattedText(cell.Text,CultureInfo.GetCultureInfo("pt-BR"),FlowDirection.LeftToRight,type,style.Font.Size*4/3*z,Brush(style.Font.Color),dpi){MaxTextWidth=available,MaxLineCount=style.Wrap?100:1,Trimming=TextTrimming.None};
     string alignment=style.Align=="general"?(cell.Number?"right":"left"):style.Align;formatted.TextAlignment=alignment is "right"?TextAlignment.Right:alignment is "center" or "centerContinuous"?TextAlignment.Center:TextAlignment.Left;
     double y=style.Vertical=="top"?rect.Top+padding:style.Vertical=="center"?rect.Top+Math.Max(0,(rect.Height-formatted.Height)/2):rect.Bottom-formatted.Height-padding;dc.DrawText(formatted,new Point(rect.Left+padding+style.Indent*8*z,y));
     if(style.Font.Underline||style.Font.Strike){double line=style.Font.Strike?y+formatted.Height*.55:y+formatted.Height-1;dc.DrawLine(new Pen(Brush(style.Font.Color),1),new Point(rect.Left+padding,line),new Point(Math.Min(rect.Right-padding,rect.Left+padding+formatted.Width),line));}dc.Pop();
    }
   }
   int sr=Math.Min(owner.row,owner.anchorRow),er=Math.Max(owner.row,owner.anchorRow)+1,sc=Math.Min(owner.column,owner.anchorColumn),ec=Math.Max(owner.column,owner.anchorColumn)+1;
   dc.DrawRectangle(null,new Pen(Brush("#107C41"),2),new Rect(48+sheet.ColumnTops[sc]*z-xScroll,24+sheet.RowTops[sr]*z-yScroll,(sheet.ColumnTops[ec]-sheet.ColumnTops[sc])*z,(sheet.RowTops[er]-sheet.RowTops[sr])*z));dc.Pop();
   dc.DrawRectangle(Brush("#F3F3F3"),null,new Rect(0,0,ActualWidth,24));dc.DrawRectangle(Brush("#F3F3F3"),null,new Rect(0,0,48,ActualHeight));
   for(int c=c0;c<=c1;c++){double x=48+sheet.ColumnTops[c]*z-xScroll,w=(sheet.ColumnTops[c+1]-sheet.ColumnTops[c])*z;if(w<=0)continue;dc.PushClip(new RectangleGeometry(new Rect(48,0,Math.Max(0,ActualWidth-48),24)));dc.DrawRectangle(c==owner.column?Brush("#D5EBDD"):Brush("#F3F3F3"),gridPen,new Rect(x,0,w,24));var label=new FormattedText(StyledWorkbook.ColumnName(c),CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),11,Brush("#444444"),dpi);dc.DrawText(label,new Point(x+(w-label.Width)/2,5));dc.Pop();}
   dc.PushClip(new RectangleGeometry(new Rect(0,24,48,Math.Max(0,ActualHeight-24))));for(int r=r0;r<=r1;r++){double y=24+sheet.RowTops[r]*z-yScroll,h=(sheet.RowTops[r+1]-sheet.RowTops[r])*z;if(h<=0)continue;dc.DrawRectangle(r==owner.row?Brush("#D5EBDD"):Brush("#F3F3F3"),gridPen,new Rect(0,y,48,h));var label=new FormattedText((r+1).ToString(),CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),11,Brush("#444444"),dpi);dc.DrawText(label,new Point(43-label.Width,y+(h-label.Height)/2));}dc.Pop();
  }
 }
}
