using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using RPMViewer.Services;
namespace RPMViewer.Viewers;

public sealed class InternetVideoViewer : UserControl,IDisposable
{
 const string Origin="https://rpm-stream.local/player";
 readonly WebView2 web=new(){DefaultBackgroundColor=System.Drawing.Color.Black,AllowExternalDrop=false};
 readonly InternetMedia media;
 readonly CancellationToken token;readonly bool pageMode,blockAds;
 readonly TextBlock status=new(){Margin=new Thickness(12,6,12,6),Text="Carregando player da Internet…",TextTrimming=TextTrimming.CharacterEllipsis};
 bool disposed;
 public event Action<bool>? FullscreenChanged;
 public event Action<string>? Shortcut;
 public InternetVideoViewer(InternetMedia link,CancellationToken cancellation,bool usePage=false,bool reduceAds=true)
 {
  media=link;token=cancellation;pageMode=usePage;blockAds=reduceAds;var layout=new DockPanel();var tools=new DockPanel{LastChildFill=true};
  var external=new Button{Content="Abrir no navegador ↗",Margin=new Thickness(4),ToolTip="Usar o navegador quando o provedor bloquear a incorporação"};
  external.Click+=(_,_)=>{try{Process.Start(new ProcessStartInfo(media.Url.AbsoluteUri){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(ex.Message,"Abrir link");}};
  DockPanel.SetDock(external,Dock.Right);tools.Children.Add(external);tools.Children.Add(new TextBlock{Text=media.Provider+(pageMode?" · página da plataforma":" · player incorporado"),VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12,4,4,4)});
  DockPanel.SetDock(tools,Dock.Top);layout.Children.Add(tools);DockPanel.SetDock(status,Dock.Bottom);layout.Children.Add(status);layout.Children.Add(web);Content=layout;Loaded+=Load;
 }
 async void Load(object sender,RoutedEventArgs e)
 {
  Loaded-=Load;
  try
  {
   var environment=await BrowserEnvironment.GetInternetAsync(token);if(disposed)return;
   await web.EnsureCoreWebView2Async(environment);if(disposed||token.IsCancellationRequested)return;var core=web.CoreWebView2;
   core.Profile.PreferredColorScheme=CoreWebView2PreferredColorScheme.Dark;
   await core.AddScriptToExecuteOnDocumentCreatedAsync(WebAppearance.DarkScrollbars);if(disposed)return;
   core.Settings.AreDevToolsEnabled=false;core.Settings.AreHostObjectsAllowed=false;core.Settings.IsWebMessageEnabled=false;
   core.Settings.IsStatusBarEnabled=false;core.Settings.IsPasswordAutosaveEnabled=false;core.Settings.IsGeneralAutofillEnabled=false;
   core.PermissionRequested+=(_,a)=>a.State=CoreWebView2PermissionState.Deny;core.DownloadStarting+=(_,a)=>a.Cancel=true;
   core.NewWindowRequested+=(_,a)=>{a.Handled=true;status.Text="Este provedor solicitou outra janela. Use Abrir no navegador.";};
   core.NavigationStarting+=(_,a)=>{if(pageMode){if(!Uri.TryCreate(a.Uri,UriKind.Absolute,out var destination)||destination.Scheme is not "https" and not "http")a.Cancel=true;}else if(a.Uri!=Origin&&a.Uri!="about:blank")a.Cancel=true;};
   core.ContainsFullScreenElementChanged+=(_,_)=>{if(!disposed)FullscreenChanged?.Invoke(core.ContainsFullScreenElement);};
   core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All,CoreWebView2WebResourceRequestSourceKinds.All);
   core.WebResourceRequested+=(_,a)=>
   {
    if(blockAds&&Uri.TryCreate(a.Request.Uri,UriKind.Absolute,out var advertised)&&OnlinePlayback.IsAdvertising(advertised)){a.Response=core.Environment.CreateWebResourceResponse(null,204,"No Content","");return;}
    if(!pageMode&&a.Request.Uri==Origin)
    {
     var html="<!doctype html><html lang='pt-BR'><meta charset='utf-8'><meta http-equiv='Content-Security-Policy' content=\"default-src 'none'; style-src 'unsafe-inline'; frame-src https://www.youtube-nocookie.com https://player.vimeo.com\"><style>html,body{margin:0;width:100%;height:100%;background:#000}iframe{width:100%;height:100%;border:0;display:block}</style><iframe title='Player de vídeo' referrerpolicy='strict-origin-when-cross-origin' src='"+WebUtility.HtmlEncode(media.EmbedUrl)+"' allow='autoplay; fullscreen; picture-in-picture' allowfullscreen></iframe></html>";
     a.Response=core.Environment.CreateWebResourceResponse(new MemoryStream(Encoding.UTF8.GetBytes(html)),200,"OK","Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store");
    }
    else if(!Uri.TryCreate(a.Request.Uri,UriKind.Absolute,out var uri)||uri.Scheme is not "https" and not "http" and not "data" and not "blob")a.Response=core.Environment.CreateWebResourceResponse(null,403,"Blocked","");
   };
   core.NavigationCompleted+=(_,a)=>{if(disposed)return;status.Text=a.IsSuccess?(blockAds?"Filtro de anúncios de rede ativo · anúncios no próprio vídeo podem permanecer.":"Filtro de anúncios de rede desativado.")+" Reprodução sujeita às permissões da plataforma.":"Não foi possível carregar o player. Verifique a conexão ou abra no navegador.";};
   core.ProcessFailed+=(_,_)=>{if(!disposed)status.Text="O player foi interrompido. Reabra o link ou use o navegador.";};
   web.PreviewKeyDown+=(_,a)=>
   {
    bool ctrl=System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Control);
    string? command=a.Key switch{System.Windows.Input.Key.F11=>"fullscreen",System.Windows.Input.Key.Escape=>"escape",System.Windows.Input.Key.O when ctrl=>"open",System.Windows.Input.Key.W when ctrl=>"close",System.Windows.Input.Key.L when ctrl&&System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Shift)=>"link",System.Windows.Input.Key.L when ctrl=>"find",_=>null};
    if(command!=null){a.Handled=true;Shortcut?.Invoke(command);}
   };
   core.Navigate(pageMode?media.Url.AbsoluteUri:Origin);
  }
  catch(OperationCanceledException){}
  catch(Exception ex){if(!disposed)status.Text="Não foi possível abrir o player. Verifique o WebView2 instalado. "+ex.Message;}
 }
 public void Dispose(){disposed=true;web.Dispose();}
}
