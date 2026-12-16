using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using Microsoft.Win32;
using RPMViewer.Services;
namespace RPMViewer.Viewers;

// Native, offline editors. No COM, Office installation, browser or remote document service.
public sealed class OfficeWorkspace:UserControl,IDisposable
{
 readonly CancellationToken token;readonly string source;LocalOfficeDocument? document;bool busy,disposed,syncing;
 readonly DockPanel root=new();readonly ContentControl body=new();readonly ComboBox sections=new(){MinWidth=150,MaxWidth=240,Margin=new Thickness(4)};
 readonly TextBlock status=new(){Text="Abrindo editor offline…",Margin=new Thickness(16,8,16,8),TextWrapping=TextWrapping.Wrap};
 readonly WrapPanel tools=new(){Margin=new Thickness(10,5,10,5)};readonly List<TextBox> editors=new();
 readonly ComboBox fonts=new(){Width=135,Margin=new Thickness(4)},sizes=new(){Width=65,Margin=new Thickness(4)};
 LocalOfficeParagraph? focused;TextBox? focusedBox;DataGrid? cells;DataTable? table;LocalOfficeSheet? sheet;
 readonly ComboBox zoom=new(){Width=90,Margin=new Thickness(4)};Viewbox? slideView;ScrollViewer? slideScroll;LocalOfficePage? slidePage;FrameworkElement? zoomTarget;

 public OfficeWorkspace(string path,LibraryStore preferences,CancellationToken cancellation)
 {
  source=path;token=cancellation;Resources=OfficeTheme.Create();Background=Brushes.Black;Foreground=new SolidColorBrush(Color.FromRgb(231,231,238));body.HorizontalContentAlignment=HorizontalAlignment.Stretch;body.VerticalContentAlignment=VerticalAlignment.Stretch;body.SizeChanged+=(_,_)=>ApplyZoom();FontFamily=new FontFamily("Segoe UI");
  var heading=new DockPanel{Margin=new Thickness(20,12,20,4)};var family=OfficeFormats.Family(path);var accent=family=="Calc"?"#188038":family=="Impress"?"#D97706":"#3975DB";
  heading.Children.Add(new Border{Background=(Brush)new BrushConverter().ConvertFromString(accent)!,CornerRadius=new CornerRadius(6),Width=30,Height=36,Child=new TextBlock{Text=family=="Calc"?"S":family=="Impress"?"P":"D",Foreground=Brushes.White,FontSize=20,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}});
  heading.Children.Add(new TextBlock{Text=Path.GetFileName(path),FontSize=18,Margin=new Thickness(12,4,0,0),TextTrimming=TextTrimming.CharacterEllipsis});DockPanel.SetDock(heading,Dock.Top);root.Children.Add(heading);
  var menu=new Menu{Margin=new Thickness(12,0,12,0)};
  void Menu(string name,params(string Name,Action Action)[] actions){var group=new MenuItem{Header=name};foreach(var a in actions){var item=new MenuItem{Header=a.Name};item.Click+=(_,_)=>Guard(a.Action);group.Items.Add(item);}menu.Items.Add(group);}
  Menu("Arquivo",("Salvar cópia · Ctrl+S",()=>_=SaveAsync()),("Salvar cópia como…",()=>_=SaveAsAsync()),("Imprimir texto da seção/aba…",()=>_=PrintAsync()));
  if(family!="Calc")Menu("Editar",("Desfazer",()=>focusedBox?.Undo()),("Refazer",()=>focusedBox?.Redo()),("Copiar",()=>focusedBox?.Copy()),("Colar",()=>focusedBox?.Paste()),("Pesquisar · Ctrl+L",Find));
  if(family=="Calc")Menu("Editar",("Copiar células",()=>{if(cells!=null&&ApplicationCommands.Copy.CanExecute(null,cells))ApplicationCommands.Copy.Execute(null,cells);}), ("Pesquisar · Ctrl+L",Find));
  if(family=="Writer")Menu("Inserir",("Parágrafo no fim do documento",AddParagraph));
  Menu("Ajuda",("Compatibilidade e limites",()=>MessageBox.Show(Window.GetWindow(this),"Editor básico próprio, totalmente local. Não é o Google Docs e não tem colaboração online.\n\nDOCX: texto, formatação de parágrafos, tabelas existentes e imagens incorporadas com layout aproximado.\nXLSX: células e abas; fórmulas são armazenadas, sem recálculo. Grade simplificada, sem fidelidade completa a gráficos/mesclagens.\nPPTX: textos das formas existentes e imagens diretas; sem temas herdados, animações ou edição de desenho.\n\nSalvar sempre cria uma cópia no mesmo formato. Recursos não exibidos permanecem no pacote. DOC/XLS/PPT e OpenDocument ainda não são editados por este mecanismo.\n\nA interface e a impressão ainda não foram validadas em Windows nesta entrega.","Office offline · experimental")));
  DockPanel.SetDock(menu,Dock.Top);root.Children.Add(menu);
  void Button(string text,Action action,string tip=""){var button=new Button{Content=text,ToolTip=tip,Padding=new Thickness(9,5,9,5),Margin=new Thickness(2),Focusable=false};button.Click+=(_,_)=>Guard(action);tools.Children.Add(button);}
  Button("↶",()=>focusedBox?.Undo(),"Desfazer neste parágrafo");Button("↷",()=>focusedBox?.Redo(),"Refazer neste parágrafo");Button("⎙",()=>_=PrintAsync(),"Imprimir texto paginado da seção/aba");
  foreach(var font in new[]{"Arial","Calibri","Cambria","Segoe UI","Times New Roman"})fonts.Items.Add(font);fonts.SelectedIndex=0;fonts.SelectionChanged+=(_,_)=>Format();tools.Children.Add(fonts);
  foreach(var size in new[]{8,10,11,12,14,16,18,20,24,28,32,36,48,72})sizes.Items.Add(size);sizes.SelectedItem=12;sizes.SelectionChanged+=(_,_)=>Format(size:sizes.SelectedItem is int n?n:null);tools.Children.Add(sizes);
  Button("B",()=>Format(bold:!(focused?.Bold??false)),"Negrito no parágrafo");Button("I",()=>Format(italic:!(focused?.Italic??false)),"Itálico no parágrafo");Button("U",()=>Format(underline:!(focused?.Underline??false)),"Sublinhar parágrafo");Button("≡",()=>Format(align:"left"),"Alinhar à esquerda");Button("☰",()=>Format(align:"center"),"Centralizar");Button("Salvar cópia",()=>_=SaveAsync());
  zoom.Items.Add("Ajustar");foreach(int percent in new[]{50,75,100,125,150,200})zoom.Items.Add(percent+"%");zoom.SelectedIndex=0;zoom.SelectionChanged+=(_,_)=>ApplyZoom();tools.Children.Add(zoom);
  var toolbar=new Border{Background=new SolidColorBrush(Color.FromRgb(21,21,27)),CornerRadius=new CornerRadius(18),Margin=new Thickness(14,4,14,8),Child=tools};DockPanel.SetDock(toolbar,Dock.Top);root.Children.Add(toolbar);
  var notice=new TextBlock{Text=family=="Calc"?"Edição local · fórmulas sem recálculo · original preservado":"Edição local · original preservado · visualização básica",Margin=new Thickness(20,2,20,6),Foreground=new SolidColorBrush(Color.FromRgb(161,161,178)),TextWrapping=TextWrapping.Wrap};DockPanel.SetDock(notice,Dock.Top);root.Children.Add(notice);
  DockPanel.SetDock(sections,Dock.Top);root.Children.Add(sections);sections.SelectionChanged+=(_,_)=>Render();DockPanel.SetDock(status,Dock.Bottom);root.Children.Add(status);root.Children.Add(body);Content=root;
  Loaded+=async(_,_)=>await LoadAsync();
 }
 async Task LoadAsync()
 {
  if(document!=null||busy||disposed)return;busy=true;tools.IsEnabled=false;
  try{var loaded=await Task.Run(()=>LocalOfficeDocument.Open(source,token),token);if(disposed)return;document=loaded;sections.ItemsSource=document.Family==".xlsx"?document.Sheets.Select(x=>x.Name).ToArray():document.Pages.Select(x=>x.Name).ToArray();sections.SelectedIndex=0;status.Text=document.ReadOnly?"Somente leitura · documento protegido, assinado, com macros ou fórmulas especiais":"Arquivo local · original preservado · edição experimental";}
  catch(OperationCanceledException){status.Text="Abertura cancelada.";}
  catch(Exception ex){AppLog.Write("Abertura no editor Office offline.",ex);status.Text=ex is InvalidDataException or System.Xml.XmlException?"Documento inválido, criptografado ou incompatível com este editor offline.":ex.Message;body.Content=new TextBlock{Text=status.Text,FontSize=18,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(40),MaxWidth=720,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};}
  finally{busy=false;tools.IsEnabled=document!=null&&!document.ReadOnly;}
 }
 void Guard(Action action){if(busy){status.Text="Aguarde a operação atual.";return;}try{action();}catch(Exception ex){status.Text=ex.Message;MessageBox.Show(Window.GetWindow(this),ex.Message,"Editor offline");}}
 void Render()
 {
  if(document==null||sections.SelectedIndex<0||disposed)return;if(cells!=null){cells.CommitEdit(DataGridEditingUnit.Cell,true);cells.CommitEdit(DataGridEditingUnit.Row,true);}table=null;cells=null;slideView=null;slideScroll=null;slidePage=null;zoomTarget=null;editors.Clear();focused=null;focusedBox=null;
  if(document.Family==".xlsx"){RenderSheet(document.Sheets[sections.SelectedIndex]);return;}
  var page=document.Pages[sections.SelectedIndex];
  if(document.Family==".pptx"){RenderSlide(page);return;}
  var paper=new StackPanel{Background=Brushes.White,Width=816,MinHeight=1056,Margin=new Thickness(24),VerticalAlignment=VerticalAlignment.Top};var inner=new StackPanel{Margin=new Thickness(64)};RenderWord(page.Root,inner,page);paper.Children.Add(inner);
  zoomTarget=paper;body.Content=new ScrollViewer{Content=paper,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};ApplyZoom();
 }
 void ApplyZoom()
 {
  bool fit=zoom.SelectedIndex<=0;double factor=double.TryParse(zoom.SelectedItem?.ToString()?.TrimEnd('%'),out var percent)?percent/100:1;
  if(slideView!=null&&slideScroll!=null&&slidePage!=null)
  {
   if(fit)factor=OfficeSlideLayout.Fit(Math.Max(1,(slideScroll.ViewportWidth>0?slideScroll.ViewportWidth:slideScroll.ActualWidth)-49),Math.Max(1,(slideScroll.ViewportHeight>0?slideScroll.ViewportHeight:slideScroll.ActualHeight)-49),slidePage.Width,slidePage.Height);
   factor=Math.Clamp(factor,.01,8);slideView.Width=slidePage.Width*factor;slideView.Height=slidePage.Height*factor;
  }
  else if(zoomTarget!=null){if(fit)factor=document?.Family==".docx"?Math.Min(1,Math.Max(100,body.ActualWidth-48)/816):1;zoomTarget.LayoutTransform=new ScaleTransform(factor,factor);}
 }
 void RenderSlide(LocalOfficePage page)
 {
  slidePage=page;var background=page.Root.Element(LocalOfficeDocument.P+"cSld")?.Element(LocalOfficeDocument.P+"bg")??page.LayoutRoot?.Element(LocalOfficeDocument.P+"cSld")?.Element(LocalOfficeDocument.P+"bg")??page.MasterRoot?.Element(LocalOfficeDocument.P+"cSld")?.Element(LocalOfficeDocument.P+"bg");
  var slide=new Canvas{Width=page.Width,Height=page.Height,Background=SlideBrush(background,Brushes.White,page),ClipToBounds=true};
  foreach(var shape in page.Root.Descendants().Where(x=>x.Name==LocalOfficeDocument.P+"sp"||x.Name==LocalOfficeDocument.P+"pic"))
  {
   var fallback=OfficeSlideLayout.Placeholder(shape,page.LayoutRoot)??OfficeSlideLayout.Placeholder(shape,page.MasterRoot);var geometry=OfficeSlideLayout.Read(shape,page.EmuScale,fallback);
   if(!double.IsFinite(geometry.Width+geometry.Height+geometry.X+geometry.Y)||geometry.Width<=0||geometry.Height<=0||geometry.Width>100000||geometry.Height>100000)continue;
   var frame=new Border{Width=geometry.Width,Height=geometry.Height,Background=SlideBrush(shape.Element(LocalOfficeDocument.P+"spPr"),Brushes.Transparent,page),RenderTransformOrigin=new Point(.5,.5)};
   Canvas.SetLeft(frame,geometry.X);Canvas.SetTop(frame,geometry.Y);var transform=new TransformGroup();if(geometry.FlipY)transform.Children.Add(new ScaleTransform(1,-1));if(Math.Abs(geometry.Rotation)>.001)transform.Children.Add(new RotateTransform(geometry.Rotation));frame.RenderTransform=transform;
   if(shape.Name==LocalOfficeDocument.P+"pic")
   {
    var blip=shape.Element(LocalOfficeDocument.P+"blipFill")?.Element(LocalOfficeDocument.A+"blip");var image=blip==null?null:Picture(page,blip);
    if(image!=null)
    {
     if(image.Source is BitmapSource bitmap)
     {
      int x=(int)Math.Floor(bitmap.PixelWidth*geometry.Crop.Left),y=(int)Math.Floor(bitmap.PixelHeight*geometry.Crop.Top),right=(int)Math.Ceiling(bitmap.PixelWidth*(1-geometry.Crop.Right)),bottom=(int)Math.Ceiling(bitmap.PixelHeight*(1-geometry.Crop.Bottom));
      if(right>x&&bottom>y&&(x!=0||y!=0||right!=bitmap.PixelWidth||bottom!=bitmap.PixelHeight)){var cropped=new CroppedBitmap(bitmap,new Int32Rect(x,y,right-x,bottom-y));cropped.Freeze();image.Source=cropped;}
     }
     image.Margin=new Thickness(0);image.MaxWidth=image.MaxHeight=double.PositiveInfinity;image.Width=geometry.Width;image.Height=geometry.Height;image.Stretch=Stretch.Fill;frame.Child=image;
    }
   }
   else
   {
    var text=new StackPanel{VerticalAlignment=geometry.Anchor=="ctr"?VerticalAlignment.Center:geometry.Anchor=="b"?VerticalAlignment.Bottom:VerticalAlignment.Top};
    foreach(var paragraph in page.Paragraphs.Where(p=>p.Element.Ancestors(LocalOfficeDocument.P+"sp").FirstOrDefault()==shape))
    {
     paragraph.Size=OfficeSlideLayout.PointSize(paragraph,shape,fallback);var alignment=paragraph.Element.Element(LocalOfficeDocument.A+"pPr")?.Attribute("algn")?.Value;paragraph.Align=alignment=="ctr"?"center":alignment=="r"?"right":alignment=="just"?"both":"left";
     var edit=Editor(paragraph,geometry.FontUnit);edit.Foreground=SlideBrush(paragraph.Element.Elements(LocalOfficeDocument.A+"r").FirstOrDefault()?.Element(LocalOfficeDocument.A+"rPr"),Brushes.Black,page);text.Children.Add(edit);
    }
    var textArea=new Border{Padding=new Thickness(geometry.LeftInset,geometry.TopInset,geometry.RightInset,geometry.BottomInset),Child=text};frame.Child=textArea;
    if(geometry.AutoFit)
    {
     double width=Math.Max(1,geometry.Width-geometry.LeftInset-geometry.RightInset),height=Math.Max(1,geometry.Height-geometry.TopInset-geometry.BottomInset);text.Measure(new Size(width,double.PositiveInfinity));
     if(text.DesiredSize.Height>height){double shrink=Math.Clamp(height/text.DesiredSize.Height,.05,1);foreach(var field in text.Children.OfType<TextBox>()){field.Tag=(double)field.Tag*shrink;field.FontSize*=shrink;}}
    }
   }
   slide.Children.Add(frame);
  }
  slideView=new Viewbox{Child=slide,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.Both,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(24)};
  var area=new Grid();area.Children.Add(slideView);slideScroll=new ScrollViewer{Content=area,HorizontalContentAlignment=HorizontalAlignment.Stretch,VerticalContentAlignment=VerticalAlignment.Stretch,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};slideScroll.SizeChanged+=(_,_)=>ApplyZoom();slideScroll.ScrollChanged+=(_,e)=>{if(Math.Abs(e.ViewportWidthChange)>.01||Math.Abs(e.ViewportHeightChange)>.01)ApplyZoom();};body.Content=slideScroll;ApplyZoom();
 }
 static Brush SlideBrush(XElement? parent,Brush fallback,LocalOfficePage page)
 {
  var fill=parent?.Name==LocalOfficeDocument.P+"bg"?parent.Element(LocalOfficeDocument.P+"bgPr")?.Element(LocalOfficeDocument.A+"solidFill"):parent?.Element(LocalOfficeDocument.A+"solidFill");
  var color=fill?.Element(LocalOfficeDocument.A+"srgbClr")?.Attribute("val")?.Value;
  if(color==null){var scheme=fill?.Element(LocalOfficeDocument.A+"schemeClr")?.Attribute("val")?.Value;
   if(scheme!=null){scheme=page.MasterRoot?.Element(LocalOfficeDocument.P+"clrMap")?.Attribute(scheme)?.Value??(scheme=="tx1"?"dk1":scheme=="bg1"?"lt1":scheme=="tx2"?"dk2":scheme=="bg2"?"lt2":scheme);var entry=page.ThemeRoot?.Descendants(LocalOfficeDocument.A+"clrScheme").FirstOrDefault()?.Elements().FirstOrDefault(x=>x.Name.LocalName==scheme);color=entry?.Element(LocalOfficeDocument.A+"srgbClr")?.Attribute("val")?.Value??entry?.Element(LocalOfficeDocument.A+"sysClr")?.Attribute("lastClr")?.Value;if(color==null&&scheme=="dk1")color="000000";else if(color==null&&scheme=="lt1")color="FFFFFF";}}
  try{return color is {Length:6}?(Brush)new BrushConverter().ConvertFromString("#"+color)!:fallback;}catch{return fallback;}
 }
 void RenderWord(XElement node,Panel panel,LocalOfficePage page)
 {
  if(node.Name==LocalOfficeDocument.W+"p"){var p=page.Paragraphs.FirstOrDefault(p=>p.Element==node);if(p!=null)panel.Children.Add(Editor(p));foreach(var image in node.Descendants(LocalOfficeDocument.A+"blip")){var picture=Picture(page,image);if(picture!=null)panel.Children.Add(picture);}return;}
  if(node.Name==LocalOfficeDocument.W+"tbl")
  {
   var grid=new Grid{Margin=new Thickness(0,6,0,10)};var rows=node.Elements(LocalOfficeDocument.W+"tr").ToArray();int columns=rows.Select(x=>x.Elements(LocalOfficeDocument.W+"tc").Count()).DefaultIfEmpty(1).Max();for(int c=0;c<columns;c++)grid.ColumnDefinitions.Add(new ColumnDefinition());
   for(int r=0;r<rows.Length;r++){grid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});int c=0;foreach(var cell in rows[r].Elements(LocalOfficeDocument.W+"tc")){var inside=new StackPanel{Margin=new Thickness(5)};foreach(var element in cell.Elements())RenderWord(element,inside,page);var frame=new Border{BorderBrush=Brushes.LightGray,BorderThickness=new Thickness(.5),Child=inside};Grid.SetRow(frame,r);Grid.SetColumn(frame,c++);grid.Children.Add(frame);}}panel.Children.Add(grid);return;
  }
  foreach(var child in node.Elements())RenderWord(child,panel,page);
 }
 Image? Picture(LocalOfficePage page,XElement blip)
 {
  try{var bytes=document?.Resource(page.Part,blip.Attribute(LocalOfficeDocument.R+"embed")?.Value??"");if(bytes==null)return null;var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.DecodePixelWidth=1000;bitmap.StreamSource=new MemoryStream(bytes);bitmap.EndInit();bitmap.Freeze();return new Image{Source=bitmap,MaxWidth=650,MaxHeight=450,Stretch=Stretch.Uniform,Margin=new Thickness(0,5,0,8)};}catch{return null;}
 }
 TextBox Editor(LocalOfficeParagraph p,double? slideFontUnit=null)
 {
  var text=new TextBox{Text=p.Text,TextWrapping=TextWrapping.Wrap,AcceptsReturn=p.Word,BorderThickness=new Thickness(0),Background=Brushes.Transparent,Foreground=Brushes.Black,Padding=new Thickness(2),Margin=new Thickness(0,1,0,4),IsReadOnly=document!.ReadOnly||p.Locked,MinHeight=slideFontUnit.HasValue?0:22,UndoLimit=100,Tag=slideFontUnit??4d/3,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};text.Style=(Style)Resources[typeof(TextBox)];if(slideFontUnit.HasValue){text.Padding=new Thickness(0);text.Margin=new Thickness(0);}Apply(p,text);text.GotKeyboardFocus+=(_,_)=>{focused=p;focusedBox=text;syncing=true;fonts.SelectedItem=p.Font;sizes.SelectedItem=(int)p.Size;syncing=false;};bool reverting=false;text.TextChanged+=(_,_)=>{if(reverting)return;try{document.SetText(p,text.Text);status.Text="● Alterações não salvas · use Salvar cópia";}catch(Exception ex){reverting=true;text.Text=p.Text;reverting=false;status.Text=ex.Message;}};editors.Add(text);return text;
 }
 static void Apply(LocalOfficeParagraph p,TextBox text){text.FontFamily=new FontFamily(p.Font);text.FontSize=Math.Clamp(p.Size*(text.Tag is double factor?factor:4d/3),.25,30000);text.FontWeight=p.Bold?FontWeights.Bold:FontWeights.Normal;text.FontStyle=p.Italic?FontStyles.Italic:FontStyles.Normal;text.TextDecorations=p.Underline?TextDecorations.Underline:null;text.TextAlignment=p.Align=="center"?TextAlignment.Center:p.Align=="right"?TextAlignment.Right:p.Align=="both"?TextAlignment.Justify:TextAlignment.Left;}
 void Format(double? size=null,bool? bold=null,bool? italic=null,bool? underline=null,string? align=null)
 {
  if(syncing||document==null||focused==null||focusedBox==null)return;Guard(()=>{document.Format(focused,fonts.SelectedItem?.ToString()??focused.Font,size??focused.Size,bold??focused.Bold,italic??focused.Italic,underline??focused.Underline,align??focused.Align);Apply(focused,focusedBox);status.Text="● Formatação do parágrafo alterada · salve uma cópia";});
 }
 void AddParagraph(){Guard(()=>{if(document==null||document.Family!=".docx")throw new NotSupportedException("Esta versão adiciona parágrafos apenas em DOCX. Novas formas/slides e abas ainda não estão disponíveis.");document.AddParagraph(document.Pages[sections.SelectedIndex]);Render();editors.LastOrDefault()?.Focus();});}
 void RenderSheet(LocalOfficeSheet selected)
 {
  fonts.IsEnabled=false;sizes.IsEnabled=false;foreach(var button in tools.Children.OfType<Button>())if(button.Content?.ToString() is "B" or "I" or "U" or "≡" or "☰" or "↶" or "↷")button.IsEnabled=false;
  sheet=selected;table=new DataTable();int columns=Math.Min(sheet.Columns+5,100),rows=Math.Min(sheet.Rows+20,2000);for(int c=1;c<=columns;c++)table.Columns.Add(LocalOfficeDocument.Column(c),typeof(string));
  for(int r=1;r<=rows;r++){var row=table.NewRow();for(int c=1;c<=columns;c++)row[c-1]=sheet.Cells.GetValueOrDefault(LocalOfficeDocument.Column(c)+r)??"";table.Rows.Add(row);}
  cells=new DataGrid{ItemsSource=table.DefaultView,AutoGenerateColumns=true,CanUserAddRows=false,CanUserDeleteRows=false,CanUserReorderColumns=false,CanUserSortColumns=false,IsReadOnly=document!.ReadOnly,EnableRowVirtualization=true,EnableColumnVirtualization=true,SelectionUnit=DataGridSelectionUnit.CellOrRowHeader,ClipboardCopyMode=DataGridClipboardCopyMode.ExcludeHeader,Background=new SolidColorBrush(Color.FromRgb(15,15,20)),Foreground=Brushes.WhiteSmoke,RowBackground=new SolidColorBrush(Color.FromRgb(15,15,20)),AlternatingRowBackground=new SolidColorBrush(Color.FromRgb(15,15,20)),GridLinesVisibility=DataGridGridLinesVisibility.All,HorizontalGridLinesBrush=new SolidColorBrush(Color.FromRgb(44,44,54)),VerticalGridLinesBrush=new SolidColorBrush(Color.FromRgb(44,44,54)),RowHeight=27,ColumnWidth=110};
  cells.LoadingRow+=(_,e)=>e.Row.Header=(e.Row.GetIndex()+1).ToString();
  table.ColumnChanging+=(_,e)=>{if(e.Column==null)return;try{document.SetCell(selected,e.Column.ColumnName+(table.Rows.IndexOf(e.Row)+1),e.ProposedValue?.ToString()??"");status.Text="● Célula alterada · fórmulas armazenadas sem recálculo · salve uma cópia";}catch(Exception ex){e.ProposedValue=e.Row[e.Column];status.Text=ex.Message;}};
  var area=new DockPanel();var formula=new TextBox{Margin=new Thickness(10,2,10,8),Padding=new Thickness(8),Foreground=Brushes.WhiteSmoke,Background=new SolidColorBrush(Color.FromRgb(20,20,25)),ToolTip="Valor ou fórmula da célula selecionada. Enter aplica; use ponto para decimais. Fórmulas não são calculadas."};var address=new TextBlock{Margin=new Thickness(12,5,12,5),Foreground=new SolidColorBrush(Color.FromRgb(161,161,178))};DockPanel.SetDock(formula,Dock.Top);area.Children.Add(formula);DockPanel.SetDock(address,Dock.Top);area.Children.Add(address);
  cells.SelectedCellsChanged+=(_,_)=>{if(cells.CurrentCell.Item is DataRowView row&&cells.CurrentCell.Column is {} col){formula.Text=row.Row[col.DisplayIndex]?.ToString()??"";address.Text=LocalOfficeDocument.Column(col.DisplayIndex+1)+(table.Rows.IndexOf(row.Row)+1);}};
  formula.KeyDown+=(_,e)=>{if(e.Key==Key.Enter&&cells.CurrentCell.Item is DataRowView row&&cells.CurrentCell.Column is {} col){row.Row[col.DisplayIndex]=formula.Text;e.Handled=true;cells.Focus();}};
  var context=new ContextMenu();var copy=new MenuItem{Header="Copiar células · Ctrl+C"};copy.Click+=(_,_)=>ApplicationCommands.Copy.Execute(null,cells);context.Items.Add(copy);var edit=new MenuItem{Header="Editar célula · F2"};edit.Click+=(_,_)=>cells.BeginEdit();context.Items.Add(edit);cells.ContextMenu=context;area.Children.Add(cells);zoomTarget=area;body.Content=area;ApplyZoom();
  status.Text=(document.ReadOnly?"Somente leitura · estrutura protegida/assinada ou fórmulas especiais · ":"")+"Grade básica · até 2.000 linhas e 100 colunas por aba nesta edição · fórmulas exibidas, sem recálculo · outras células preservadas";
 }
 public Task<bool> SaveAsync()=>SaveAsAsync();
 public Task<bool> SaveAsAsync()=>SaveCoreAsync(true);
 async Task<bool> SaveCoreAsync(bool background)
 {
  if(document==null||busy||disposed)return false;
  if(cells!=null){cells.CommitEdit(DataGridEditingUnit.Cell,true);cells.CommitEdit(DataGridEditingUnit.Row,true);}
  var dialog=new SaveFileDialog{Title="Salvar cópia editada · original preservado",FileName=Path.GetFileNameWithoutExtension(source)+"-editado"+document.Family,InitialDirectory=Path.GetDirectoryName(source),Filter="Mesmo formato|*"+document.Family,DefaultExt=document.Family,AddExtension=true,OverwritePrompt=false};
  if(dialog.ShowDialog(Window.GetWindow(this))!=true)return false;
  var model=document;busy=true;tools.IsEnabled=false;body.IsEnabled=false;sections.IsEnabled=false;
  try{if(background)await Task.Run(()=>model.SaveCopy(dialog.FileName,token),token);else model.SaveCopy(dialog.FileName,token);status.Text="Cópia salva: "+dialog.FileName+" · original preservado";return true;}catch(Exception ex){MessageBox.Show(Window.GetWindow(this),ex.Message,"Não foi possível salvar a cópia");return false;}
  finally{busy=false;tools.IsEnabled=!model.ReadOnly;body.IsEnabled=true;sections.IsEnabled=true;}
 }

 public Task PrintAsync()
 {
  Guard(()=>
  {
   if(document==null)return;if(cells!=null){cells.CommitEdit(DataGridEditingUnit.Cell,true);cells.CommitEdit(DataGridEditingUnit.Row,true);}
   var flow=new System.Windows.Documents.FlowDocument{FontFamily=new FontFamily("Arial"),FontSize=16,PagePadding=new Thickness(48)};
   flow.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(Path.GetFileName(source)+" · "+sections.SelectedItem+" · impressão textual aproximada")){FontWeight=FontWeights.Bold});
   if(document.Family==".xlsx"&&table!=null){foreach(DataRow row in table.Rows)if(row.ItemArray.Any(x=>!string.IsNullOrWhiteSpace(x?.ToString())))flow.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(string.Join(" | ",row.ItemArray))){FontFamily=new FontFamily("Consolas"),FontSize=12});}
   else if(sections.SelectedIndex>=0)foreach(var p in document.Pages[sections.SelectedIndex].Paragraphs)flow.Blocks.Add(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(p.Text)){FontSize=p.Size*4/3,FontWeight=p.Bold?FontWeights.Bold:FontWeights.Normal,FontStyle=p.Italic?FontStyles.Italic:FontStyles.Normal});
   var dialog=new PrintDialog();if(dialog.ShowDialog()==true){flow.PageWidth=dialog.PrintableAreaWidth;flow.PageHeight=dialog.PrintableAreaHeight;dialog.PrintDocument(((System.Windows.Documents.IDocumentPaginatorSource)flow).DocumentPaginator,"RPM Viewer · texto da seção/aba");}
  });return Task.CompletedTask;
 }
 ContentSearchDialog? search;
 public void Find()
 {
  if(search!=null){search.FocusQuery();return;}search=new ContentSearchDialog(Window.GetWindow(this),"",term=>{if(string.IsNullOrEmpty(term))return Task.FromResult("Informe um texto.");foreach(var box in editors){int start=box==focusedBox?box.SelectionStart+box.SelectionLength:0;int index=box.Text.IndexOf(term,Math.Clamp(start,0,box.Text.Length),StringComparison.CurrentCultureIgnoreCase);if(index<0)index=box.Text.IndexOf(term,StringComparison.CurrentCultureIgnoreCase);if(index>=0){box.Focus();box.Select(index,term.Length);box.BringIntoView();return Task.FromResult("Ocorrência na seção atual.");}}if(table!=null&&cells!=null){for(int r=0;r<table.Rows.Count;r++)for(int c=0;c<table.Columns.Count;c++)if((table.Rows[r][c]?.ToString()??"").Contains(term,StringComparison.CurrentCultureIgnoreCase)){cells.SelectedCells.Clear();cells.CurrentCell=new DataGridCellInfo(table.DefaultView[r],cells.Columns[c]);cells.ScrollIntoView(table.DefaultView[r],cells.Columns[c]);return Task.FromResult("Ocorrência na aba atual.");}}return Task.FromResult("Texto não encontrado na seção atual.");});search.Closed+=(_,_)=>search=null;search.Show();
 }
 public bool ConfirmLeave()
 {
  if(busy&&document!=null){MessageBox.Show(Window.GetWindow(this),"Aguarde o salvamento terminar antes de fechar.","Salvando cópia");return false;}
  if(cells!=null){if(!cells.CommitEdit(DataGridEditingUnit.Cell,true)||!cells.CommitEdit(DataGridEditingUnit.Row,true))return false;}
  if(document?.Dirty!=true)return true;var result=MessageBox.Show(Window.GetWindow(this),"Salvar uma cópia das alterações antes de fechar?","Alterações não salvas",MessageBoxButton.YesNoCancel);return result==MessageBoxResult.No||result==MessageBoxResult.Yes&&SaveCoreAsync(false).GetAwaiter().GetResult();
 }
 public void Dispose(){disposed=true;search?.Close();editors.Clear();document=null;table?.Dispose();}
}
