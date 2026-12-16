using System.Text;
using System.Windows;
using System.Windows.Controls;
using RPMViewer.Services;

namespace RPMViewer.Viewers;
public sealed class SaveTextOptionsDialog : Window
{
 readonly ComboBox encoding=new(){MinWidth=240,Margin=new Thickness(0,5,0,15)};
 readonly ComboBox newline=new(){MinWidth=240,Margin=new Thickness(0,5,0,15)};
 readonly CheckBox backup=new(){Content="Criar backup ao substituir um arquivo",IsChecked=true,Margin=new Thickness(0,5,0,15)};
 readonly TextDocument document;
 public TextWriteOptions Options {get;private set;}=new();
 public SaveTextOptionsDialog(TextDocument source)
 {
  document=source;Title="Salvar como — opções de texto";Width=470;MinWidth=360;SizeToContent=SizeToContent.Height;MaxHeight=650;ResizeMode=ResizeMode.CanResize;WindowStartupLocation=WindowStartupLocation.CenterOwner;ShowInTaskbar=false;
  var panel=new StackPanel{Margin=new Thickness(24)};
  panel.Children.Add(new TextBlock{Text="Salvar uma versão do arquivo",FontSize=20,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,18)});
  panel.Children.Add(new TextBlock{Text="Codificação"});
  foreach(var value in new[]{"Preservar ("+source.Encoding.WebName+")","UTF-8 sem BOM","UTF-8 com BOM","UTF-16 com BOM","Windows-1252"})encoding.Items.Add(value);
  encoding.SelectedIndex=0;panel.Children.Add(encoding);panel.Children.Add(new TextBlock{Text="Quebras de linha"});
  foreach(var value in new[]{"Preservar convenção atual","Windows — CRLF","Unix — LF","Clássico — CR"})newline.Items.Add(value);
  newline.SelectedIndex=0;panel.Children.Add(newline);panel.Children.Add(backup);
  panel.Children.Add(new TextBlock{Text="Na próxima tela, escolha a pasta, o nome e a extensão. A mudança de extensão não converte o conteúdo em documento Office.",TextWrapping=TextWrapping.Wrap,Opacity=.7,Margin=new Thickness(0,0,0,18)});
  var actions=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Right};var cancel=new Button{Content="Cancelar",IsCancel=true,MinWidth=95,Margin=new Thickness(4)};var next=new Button{Content="Escolher local…",IsDefault=true,MinWidth=140,Margin=new Thickness(4)};
  next.Click+=(_,_)=>{Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);Encoding e=encoding.SelectedIndex switch{1=>new UTF8Encoding(false,true),2=>new UTF8Encoding(true,true),3=>new UnicodeEncoding(false,true,true),4=>Encoding.GetEncoding(1252,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback),_=>document.Encoding};
   var nl=newline.SelectedIndex switch{1=>"\r\n",2=>"\n",3=>"\r",_=>document.NewLine};
   bool bom=encoding.SelectedIndex switch{1 or 4=>false,2 or 3=>true,_=>document.HasBom};Options=new(e,nl,bom,KeepBackup:backup.IsChecked==true);DialogResult=true;};
  actions.Children.Add(cancel);actions.Children.Add(next);panel.Children.Add(actions);Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
 }
}
