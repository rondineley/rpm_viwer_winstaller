using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using RPMViewer.Services;

namespace RPMViewer.Viewers;

public sealed class TextEditorViewer : UserControl, IDisposable
{
 readonly TextBox editor=new(){AcceptsReturn=true,AcceptsTab=true,FontFamily=new FontFamily("Consolas"),FontSize=14,FontWeight=FontWeights.Normal,
  Background=Brushes.Black,Foreground=UiColors.GreenBrush,BorderThickness=new Thickness(0),
  Padding=new Thickness(20,14,20,14),HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
  TextWrapping=TextWrapping.NoWrap,IsUndoEnabled=true,UndoLimit=200,IsEnabled=false};
 string searchTerm="";ContentSearchDialog? searchDialog;
 readonly TextBlock status=new(){Margin=new Thickness(12,7,12,7),Foreground=UiColors.GreenBrush,Text="Carregando texto…"};
 readonly CancellationToken token;
 readonly LibraryStore store;
 TextDocument? document;
 string source, savedText="";
 bool disposed,loading,busy;
 public bool IsDirty=>document!=null&&editor.Text!=savedText;
 public event Action<string>? PathChanged;
 public TextEditorViewer(string path,CancellationToken cancellation,LibraryStore preferences)
 {
  source=path;token=cancellation;store=preferences;editor.FontSize=store.Settings.TextFontSize;editor.TextWrapping=store.Settings.TextWrap?TextWrapping.Wrap:TextWrapping.NoWrap;
  var layout=new DockPanel();var tools=new WrapPanel{Background=new SolidColorBrush(Color.FromRgb(17,17,22)),Margin=new Thickness(0,0,0,1)};
  void Button(string label,Action action){var b=new Button{Content=label,FontSize=12,Padding=new Thickness(10,5,10,5),Margin=new Thickness(3)};b.Click+=(_,_)=>action();tools.Children.Add(b);}
  void Popup(string label,params (string Label,Action Action)[] entries)
  {
   var button=new Button{Content=label,FontSize=12,Margin=new Thickness(3),Padding=new Thickness(10,5,10,5)};
   button.Click+=(_,_)=>{var popup=new ContextMenu{PlacementTarget=button};foreach(var entry in entries){var item=new MenuItem{Header=entry.Label};item.Click+=(_,_)=>entry.Action();popup.Items.Add(item);}popup.IsOpen=true;};tools.Children.Add(button);
  }
  Popup("Arquivo",("Salvar · Ctrl+S",()=>_=SaveAsync()),("Salvar como… · Ctrl+Shift+S",()=>_=SaveAsync(true)),("Imprimir… · Ctrl+P",Print));
  Popup("Editar",("Desfazer",()=>editor.Undo()),("Refazer",()=>editor.Redo()),("Selecionar tudo",()=>editor.SelectAll()),("Pesquisar · Ctrl+L",FocusSearch));
  Popup("Exibir",("Quebra de linha",()=>editor.TextWrapping=editor.TextWrapping==TextWrapping.NoWrap?TextWrapping.Wrap:TextWrapping.NoWrap),("Aumentar fonte",()=>editor.FontSize=Math.Min(32,editor.FontSize+1)),("Diminuir fonte",()=>editor.FontSize=Math.Max(9,editor.FontSize-1)));
  Popup("Codificação",("Reabrir como Windows-1252",()=>{if(ConfirmLeave())_=LoadAsync(true);}));
  Button("Salvar",()=>_=SaveAsync());
  editor.IsInactiveSelectionHighlightEnabled=true;editor.SelectionBrush=new SolidColorBrush(Color.FromRgb(109,88,164));
  Resources[SystemColors.InactiveSelectionHighlightBrushKey]=new SolidColorBrush(Color.FromRgb(65,52,95));Resources[SystemColors.InactiveSelectionHighlightTextBrushKey]=Brushes.White;
  status.TextTrimming=TextTrimming.CharacterEllipsis;
  DockPanel.SetDock(tools,Dock.Top);layout.Children.Add(tools);DockPanel.SetDock(status,Dock.Bottom);layout.Children.Add(status);layout.Children.Add(editor);Content=layout;
  var menu=new ContextMenu();
  foreach(var item in new[]{("Desfazer",ApplicationCommands.Undo),("Refazer",ApplicationCommands.Redo),("Recortar",ApplicationCommands.Cut),("Copiar",ApplicationCommands.Copy),("Colar",ApplicationCommands.Paste),("Selecionar tudo",ApplicationCommands.SelectAll)})
   menu.Items.Add(new MenuItem{Header=item.Item1,Command=item.Item2,CommandTarget=editor});
  editor.ContextMenu=menu;
  editor.TextChanged+=(_,_)=>UpdateStatus();editor.SelectionChanged+=(_,_)=>UpdateStatus();
  editor.PreviewMouseWheel+=(_,e)=>{if(Keyboard.Modifiers.HasFlag(ModifierKeys.Control)){editor.FontSize=Math.Clamp(editor.FontSize+(e.Delta>0?1:-1),9,32);e.Handled=true;}};
  Loaded+=async(_,_)=>{if(!loading&&document==null)await LoadAsync();};
 }
 async Task LoadAsync(bool legacy=false)
 {
  if(busy||disposed)return;loading=true;busy=true;editor.IsEnabled=false;
  try
  {
   var loaded=await Task.Run(()=>TextDocument.Load(source,token,legacy),token);
   if(disposed||token.IsCancellationRequested)return;
   document=loaded;editor.IsUndoEnabled=false;editor.Text=loaded.Text;editor.IsUndoEnabled=true;savedText=editor.Text;editor.IsEnabled=true;editor.Focus();UpdateStatus();
  }
  catch(OperationCanceledException){}
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){if(!disposed){status.Text=ex.Message;status.ToolTip=ex.Message;}}
  finally{busy=false;loading=false;}
 }
 public async Task<bool> SaveAsync(bool saveAs=false)
 {
  if(document==null||busy||disposed)return false;
  busy=true;editor.IsEnabled=false;
  try
  {
   string? destination=null;TextWriteOptions options=new();
   if(saveAs)
   {
    var owner=Window.GetWindow(this);var choices=new SaveTextOptionsDialog(document){Owner=owner};
    if(choices.ShowDialog()!=true)return false;options=choices.Options;
    var ext=System.IO.Path.GetExtension(source);
    var filter=string.IsNullOrEmpty(ext)?"Todos os arquivos|*.*":"Formato atual ("+ext+")|*"+ext+"|Texto (*.txt)|*.txt|Todos os arquivos|*.*";
    var dialog=new SaveFileDialog{Title="Salvar como",FileName=System.IO.Path.GetFileName(source),InitialDirectory=System.IO.Path.GetDirectoryName(source),Filter=filter,DefaultExt=ext,AddExtension=true,OverwritePrompt=true,RestoreDirectory=true,ValidateNames=true};
    if(dialog.ShowDialog(owner)!=true)return false;destination=dialog.FileName;
    bool exists=File.Exists(destination);
    var hash=exists?await Task.Run(()=>TextDocument.FileHash(destination)):null;
    options=options with{Overwrite=exists,ExpectedDestinationHash=hash};
   }
   var text=editor.Text;status.Text="Salvando…";
   await Task.Run(()=>document.Save(text,destination,options));savedText=text;source=document.Path;PathChanged?.Invoke(source);UpdateStatus();return true;
  }
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or System.Text.EncoderFallbackException or ArgumentException)
  {MessageBox.Show(Window.GetWindow(this),ex.Message,"Não foi possível salvar");return false;}
  finally{busy=false;editor.IsEnabled=!disposed;}
 }
 // Called before any navigation, close, drag/drop or external open can replace this editor.
 public bool ConfirmLeave()
 {
  if(busy){MessageBox.Show("Aguarde a operação do editor terminar.","RPM Viewer");return false;}
  if(!IsDirty)return true;
  var answer=MessageBox.Show("Salvar as alterações em "+System.IO.Path.GetFileName(source)+"?", "Alterações não salvas",MessageBoxButton.YesNoCancel,MessageBoxImage.Question);
  if(answer==MessageBoxResult.Cancel)return false;if(answer==MessageBoxResult.No)return true;
  try{document!.Save(editor.Text);savedText=editor.Text;UpdateStatus();return true;}
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or System.Text.EncoderFallbackException){MessageBox.Show(ex.Message,"Não foi possível salvar");return false;}
 }
 public void FocusSearch()
 {
  if(searchDialog!=null){searchDialog.FocusQuery();return;}
  var dialog=new ContentSearchDialog(Window.GetWindow(this),searchTerm,term=>
  {searchTerm=term;return Task.FromResult(FindNext());},(term,value)=>
  {
   searchTerm=term;if(document==null||busy)return Task.FromResult("Aguarde o arquivo carregar.");
   if(string.IsNullOrEmpty(term))return Task.FromResult("Informe um texto a pesquisar.");
   if(!editor.SelectedText.Equals(term,StringComparison.OrdinalIgnoreCase))return Task.FromResult(FindNext());
   editor.SelectedText=value;return Task.FromResult("Seleção substituída. "+FindNext());
  });
  searchDialog=dialog;dialog.Closed+=(_,_)=>searchDialog=null;dialog.Show();
 }
 string FindNext()
 {
  if(document==null||busy)return "Aguarde o arquivo carregar.";
  if(string.IsNullOrEmpty(searchTerm))return "Informe um texto a pesquisar.";
  int at=ContentSearch.Next(editor.Text,searchTerm,editor.SelectionStart+editor.SelectionLength);
  if(at<0){status.Text="Texto não encontrado.";return status.Text;}
  editor.Select(at,searchTerm.Length);int line=editor.GetLineIndexFromCharacterIndex(at);editor.ScrollToLine(line);return $"Ocorrência na linha {line+1}. Enter para continuar; a pesquisa retorna ao início.";
 }
 void UpdateStatus()
 {
  if(document==null)return;
  var line=editor.GetLineIndexFromCharacterIndex(editor.CaretIndex);var start=line>=0?editor.GetCharacterIndexFromLineIndex(line):0;
  status.Text=$"{(IsDirty?"● Não salvo · ":"")}{document.Encoding.WebName}{(document.HasBom?" BOM":"")} · {(document.NewLine=="\r\n"?"CRLF":document.NewLine=="\n"?"LF":"CR")} · Linha {line+1}, coluna {editor.CaretIndex-Math.Max(0,start)+1} · Texto/código (sem execução)";
 }
 public void Print()
 {
  if(document==null)return;
  var dialog=new PrintDialog();if(dialog.ShowDialog()!=true)return;
  var doc=new System.Windows.Documents.FlowDocument(new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run(editor.Text)))
  {FontFamily=new FontFamily("Consolas"),FontSize=10,Foreground=Brushes.Black,Background=Brushes.White,PageWidth=dialog.PrintableAreaWidth,PageHeight=dialog.PrintableAreaHeight,PagePadding=new Thickness(30),ColumnWidth=dialog.PrintableAreaWidth};
  dialog.PrintDocument(((System.Windows.Documents.IDocumentPaginatorSource)doc).DocumentPaginator,System.IO.Path.GetFileName(source));
 }
 public void Dispose(){disposed=true;searchDialog?.Close();store.Settings.TextFontSize=editor.FontSize;store.Settings.TextWrap=editor.TextWrapping==TextWrapping.Wrap;store.Save();}
}
