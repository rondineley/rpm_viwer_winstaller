using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
namespace RPMViewer.Viewers;
public sealed class ContentSearchDialog : Window
{
 readonly TextBox query=new(){MinWidth=220,Margin=new Thickness(0,10,0,12)};
 readonly TextBlock result=new(){TextWrapping=TextWrapping.Wrap,Opacity=.75,Margin=new Thickness(0,12,0,0)};
 bool running;
 public ContentSearchDialog(Window owner,string initial,Func<string,Task<string>> find,Func<string,string,Task<string>>? replace=null)
 {
  Owner=owner;Title="Pesquisar no arquivo";Width=480;MinWidth=360;MaxHeight=560;SizeToContent=SizeToContent.Height;WindowStartupLocation=WindowStartupLocation.CenterOwner;ShowInTaskbar=false;
  var panel=new StackPanel{Margin=new Thickness(24)};panel.Children.Add(new TextBlock{Text="Pesquisar no arquivo",FontSize=21,FontWeight=FontWeights.SemiBold});query.Text=initial;query.ToolTip="Texto a pesquisar · Enter para a próxima ocorrência";panel.Children.Add(query);
  var actions=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Right};var close=new Button{Content="Fechar"};close.Click+=(_,_)=>Close();var next=new Button{Content="Localizar próximo",IsDefault=true,Background=new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(71,58,116))};
  async Task Run(Func<Task<string>> operation){if(running)return;running=true;next.IsEnabled=false;try{result.Text=await operation();}catch(OperationCanceledException){result.Text="Pesquisa cancelada.";}catch(Exception ex){result.Text=ex.Message;}finally{running=false;next.IsEnabled=true;}}
  next.Click+=async(_,_)=>await Run(()=>find(query.Text));actions.Children.Add(close);actions.Children.Add(next);panel.Children.Add(actions);
  if(replace!=null)
  {
   var replacement=new TextBox{Margin=new Thickness(0,8,0,8),ToolTip="Novo texto para a ocorrência selecionada"};var replacePanel=new StackPanel();replacePanel.Children.Add(replacement);var button=new Button{Content="Substituir seleção e localizar próxima",HorizontalAlignment=HorizontalAlignment.Right};button.Click+=async(_,_)=>await Run(()=>replace(query.Text,replacement.Text));replacePanel.Children.Add(button);panel.Children.Add(new Expander{Header="Opções de substituição",Content=replacePanel,Margin=new Thickness(0,16,0,0)});
  }
  panel.Children.Add(result);Content=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
  PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Escape){Close();e.Handled=true;}else if(Keyboard.Modifiers.HasFlag(ModifierKeys.Control)&&e.Key is Key.L or Key.F){FocusQuery();e.Handled=true;}};Loaded+=(_,_)=>FocusQuery();
 }
 public void FocusQuery(){Activate();query.Focus();query.SelectAll();}
}
