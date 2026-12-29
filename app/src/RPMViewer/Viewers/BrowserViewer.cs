using Markdig;
using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using RPMViewer.Services;
namespace RPMViewer.Viewers;
public sealed class BrowserViewer : UserControl, IDisposable
{
 readonly WebView2 web=new(){AllowExternalDrop=false}; readonly string source; readonly CancellationToken token;
 string? asset; string mime=""; bool disposed; ulong? activeNavigation;
 ImageWindowRegion? imageRegion;MediaFloatingPanel? imagePanel;Window? imageOwner;
 public event Action<int>? NavigateImage;
 public event Action<int,int,int>? ImageStateChanged;
 public event Action? Ready;
 public event Action<string>? Shortcut;
 public event Action? ToggleSlides;
 public BrowserViewer(string path,CancellationToken cancellation=default){source=path;token=cancellation;Background=System.Windows.Media.Brushes.Transparent;web.DefaultBackgroundColor=System.Drawing.Color.Transparent;Content=web;Loaded+=Load;}
 async void Load(object sender,RoutedEventArgs e)
 {
  Loaded-=Load;
  try
  {
   if(FileKinds.Kind(source)=="Imagens"){StartImagePanel();imageRegion=new ImageWindowRegion(()=>imagePanel?.Handle??web.Handle);imageRegion.HideUntilReady();}
   var env=await BrowserEnvironment.GetAsync(token);
   if(disposed)return;
   await web.EnsureCoreWebView2Async(env); if(disposed)return; token.ThrowIfCancellationRequested();
   var core=web.CoreWebView2;imageRegion?.HideUntilReady();
   web.SizeChanged+=(_,_)=>{if(imageRegion?.Clip is {} clip)imageRegion.Update(clip);};
   if(System.IO.Path.GetExtension(source).Equals(".pdf",StringComparison.OrdinalIgnoreCase))core.Profile.PreferredColorScheme=CoreWebView2PreferredColorScheme.Dark;
   core.Profile.PreferredColorScheme=CoreWebView2PreferredColorScheme.Dark;
   await core.AddScriptToExecuteOnDocumentCreatedAsync(WebAppearance.DarkScrollbars);if(disposed)return;
   core.Settings.AreDevToolsEnabled=false;core.Settings.AreHostObjectsAllowed=false;core.Settings.IsStatusBarEnabled=false;
   core.Settings.IsPasswordAutosaveEnabled=false;core.Settings.IsGeneralAutofillEnabled=false;
   core.PermissionRequested+=(_,a)=>a.State=CoreWebView2PermissionState.Deny;
   core.NewWindowRequested+=(_,a)=>a.Handled=true;
   core.DownloadStarting+=(_,a)=>a.Cancel=true;
   core.NavigationCompleted+=(_,a)=>
   {
    if(disposed||token.IsCancellationRequested||a.WebErrorStatus==CoreWebView2WebErrorStatus.OperationCanceled||a.NavigationId!=activeNavigation)return;
    if(a.IsSuccess){if(FileKinds.Kind(source)!="Imagens")Ready?.Invoke();}
    else{AppLog.Write("Falha de navegação local: "+a.WebErrorStatus);Content=new TextBlock{Text="Não foi possível carregar o arquivo.\nVerifique se ele ainda está disponível. Erro: "+a.WebErrorStatus,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(30)};}
   };
   core.ProcessFailed+=(_,a)=>{if(disposed)return;AppLog.Write("Falha no processo do leitor: "+a.ProcessFailedKind);Content=new TextBlock{Text="O mecanismo de leitura foi interrompido. Feche este arquivo e tente abri-lo novamente.",TextWrapping=TextWrapping.Wrap,Margin=new Thickness(30)};};
   web.PreviewKeyDown+=(_,a)=>
   {
    var ctrl=System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Control);
    var command=a.Key switch {System.Windows.Input.Key.F11=>"fullscreen",System.Windows.Input.Key.Escape=>"escape",System.Windows.Input.Key.O when ctrl=>"open",System.Windows.Input.Key.W when ctrl=>"close",System.Windows.Input.Key.L when ctrl&&System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Shift)=>"link",System.Windows.Input.Key.L when ctrl=>"find",_=>null};
    if(command!=null){a.Handled=true;Dispatcher.BeginInvoke(new Action(()=>Shortcut?.Invoke(command)));}
   };
   core.NavigationStarting+=(_,a)=>{if(a.Uri!="about:blank" && a.Uri.Split('#')[0]!=new Uri(source).AbsoluteUri && a.Uri!="https://rpm.local/asset" && a.Uri!="https://rpm.local/view")a.Cancel=true;else activeNavigation=a.NavigationId;};
   core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All);
   core.WebResourceRequested+=(_,a)=>
   {
    if(a.Request.Uri=="https://rpm.local/view")
    {a.Response=core.Environment.CreateWebResourceResponse(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(ImageHtml)),200,"OK","Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store");}
    else if(a.Request.Uri=="https://rpm.local/asset" && asset!=null)
    {try{a.Response=core.Environment.CreateWebResourceResponse(File.OpenRead(asset),200,"OK","Content-Type: "+mime);}catch{a.Response=core.Environment.CreateWebResourceResponse(null,404,"Not Found","");}}
    else if(a.Request.Uri.StartsWith("http",StringComparison.OrdinalIgnoreCase))a.Response=core.Environment.CreateWebResourceResponse(null,403,"Local only","");
   };
   core.WebMessageReceived+=(_,a)=>{if(disposed||token.IsCancellationRequested)return;var m=a.TryGetWebMessageAsString();if(ImageViewportClip.TryParse(m,out var clip)){imageRegion?.Update(clip);return;}if(m=="imageerror"){imageRegion?.Restore();return;}if(m=="imageready")Ready?.Invoke();if(m=="next")NavigateImage?.Invoke(1);if(m=="prev")NavigateImage?.Invoke(-1);if(m=="slides")ToggleSlides?.Invoke();if(m.StartsWith("key:"))Shortcut?.Invoke(m[4..]);if(m.StartsWith("state:")){var v=m[6..].Split(',');if(v.Length==3&&int.TryParse(v[0],out var w)&&int.TryParse(v[1],out var h)&&int.TryParse(v[2],out var z))ImageStateChanged?.Invoke(w,h,z);}};
   if(System.IO.Path.GetExtension(source).Equals(".pdf",StringComparison.OrdinalIgnoreCase)) {web.Source=new Uri(source);return;}
   if(FileKinds.Kind(source)=="Imagens")
   {
    asset=source;mime="image/"+System.IO.Path.GetExtension(source).TrimStart('.');
    if(mime is "image/tif" or "image/tiff" or "image/bmp")
    {
     asset=System.IO.Path.Combine(LibraryStore.Cache,LibraryStore.Key(source)+".image.png");mime="image/png";
     if(!File.Exists(asset))await Task.Run(()=>{using var input=File.OpenRead(source);var decoder=BitmapDecoder.Create(input,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);var encoder=new PngBitmapEncoder();encoder.Frames.Add(decoder.Frames[0]);using var output=File.Create(asset);encoder.Save(output);},token);
    }
    if(!disposed)core.Navigate("https://rpm.local/view");return;
   }
   var text=await File.ReadAllTextAsync(source,token);token.ThrowIfCancellationRequested();if(disposed)return;
   var content=System.IO.Path.GetExtension(source).Equals(".md",StringComparison.OrdinalIgnoreCase)?Markdig.Markdown.ToHtml(text,new Markdig.MarkdownPipelineBuilder().DisableHtml().Build()):"<pre>"+WebUtility.HtmlEncode(text)+"</pre>";
   // Markdown links and images are inert: no external navigation or resources are allowed.
   web.NavigateToString("<!doctype html><html lang='pt-BR'><meta charset='utf-8'><meta http-equiv='Content-Security-Policy' content=\"default-src 'none'; style-src 'unsafe-inline'; base-uri 'none'; form-action 'none'\"><style>body{max-width:880px;margin:40px auto;padding:24px;font:17px/1.7 Segoe UI;background:#000;color:#ddd}pre{white-space:pre-wrap}img{display:none}</style><body>"+content+"</body></html>");
  }
  catch(OperationCanceledException){if(!disposed)Content=new TextBlock{Text="Leitura cancelada.",Margin=new Thickness(30)};}
  catch(Exception ex) when(ex is not OutOfMemoryException){AppLog.Write("Falha no leitor de conteúdo.",ex);if(!disposed)Content=new TextBlock{Text="Não foi possível abrir o conteúdo.\n"+ex.Message+(WebRuntime.BundledPath==null?"\nPara PDFs e imagens animadas/WEBP, é necessário o Microsoft Edge WebView2 Runtime.":"\nMantenha a pasta WebView2Runtime ao lado do EXE. No Windows 10, use uma pasta local em disco NTFS."),TextWrapping=TextWrapping.Wrap,Margin=new Thickness(30)};}
 }
 void StartImagePanel()
 {
  if(imagePanel!=null)return;imageOwner=Window.GetWindow(this);if(imageOwner==null)return;
  Content=null;imagePanel=new MediaFloatingPanel(imageOwner,web,keys:(sender,e)=>{if(imageOwner is MainWindow main)main.MediaKeys(sender,e);},behindOverlays:true,opaque:true);
  LayoutUpdated+=PositionImagePanel;imageOwner.LocationChanged+=PositionImagePanel;imageOwner.StateChanged+=PositionImagePanel;PositionImagePanel(null,EventArgs.Empty);
 }
 void PositionImagePanel(object? sender,EventArgs e)
 {if(disposed||!IsVisible||!IsLoaded)imagePanel?.Hide();else imagePanel?.Place(this,0,0,Math.Max(1,ActualWidth),Math.Max(1,ActualHeight));}
 public bool ForwardOutsideWheel(int delta,Point point)
 {
  if(disposed||imageRegion?.Clip is not {} clip||web.CoreWebView2==null||ActualWidth<=0||ActualHeight<=0)return false;
  double x=point.X*clip.ViewWidth/ActualWidth,y=point.Y*clip.ViewHeight/ActualHeight;
  if(x<0||y<0||x>=clip.ViewWidth||y>=clip.ViewHeight||clip.Contains(x,y))return false;
  _=ForwardWheelAsync(delta,x,y);return true;
 }
 async Task ForwardWheelAsync(int delta,double x,double y)
 {
  try{await web.ExecuteScriptAsync("viewerWheel("+string.Join(",",new[]{(double)delta,x,y}.Select(v=>v.ToString(System.Globalization.CultureInfo.InvariantCulture)))+")");}
  catch(Exception ex)when(ex is not OutOfMemoryException){if(!disposed)AppLog.Write("Zoom nas margens da imagem.",ex);}
 }
 public async Task CommandAsync(string command)
 {
  if(disposed||web.CoreWebView2==null)return;
  var allowed=new[]{"rotate","rotateleft","fit","fill","original","in","out"};if(!allowed.Contains(command))return;
  try{await web.ExecuteScriptAsync("viewerCommand("+System.Text.Json.JsonSerializer.Serialize(command)+")");}catch(Exception ex){if(!disposed)MessageBox.Show(ex.Message,"RPM Viewer");}
 }
 public async Task ZoomAsync(int percent){if(disposed||web.CoreWebView2==null)return;percent=Math.Clamp(percent,1,3000);await web.ExecuteScriptAsync("setZoom("+percent.ToString(System.Globalization.CultureInfo.InvariantCulture)+")");}
 public Task PrintAsync()
 {
  if(!disposed&&web.CoreWebView2!=null)web.CoreWebView2.ShowPrintUI(CoreWebView2PrintDialogKind.System);
  return Task.CompletedTask;
 }
 public void Dispose(){if(imageOwner!=null){imageOwner.LocationChanged-=PositionImagePanel;imageOwner.StateChanged-=PositionImagePanel;}LayoutUpdated-=PositionImagePanel;imageRegion?.Dispose();imageRegion=null;disposed=true;web.Dispose();imagePanel?.Dispose();imagePanel=null;}
 const string ImageHtml="""
 <!doctype html><html lang="pt-BR"><meta charset="utf-8"><style>
 *{box-sizing:border-box}html,body{margin:0;width:100%;height:100%;background:transparent;color:#ddd;font:13px Segoe UI;overflow:hidden}
 #stage{position:absolute;inset:0;overflow:hidden}
 img{position:absolute;left:50%;top:50%;transform-origin:center;max-width:none;user-select:none;touch-action:none;background:transparent}
 .arrow{display:none}
 #error{position:absolute;inset:0;display:none;align-items:center;justify-content:center}
 @media print{body,#stage{overflow:visible;background:white}#stage{position:static;height:95vh}.arrow{display:none}img{max-width:100%;max-height:95vh;position:static;display:block;margin:auto;transform:none!important;object-fit:contain;background:none;outline:none!important}}
 </style><div id="stage"><img id="photo" src="https://rpm.local/asset" draggable="false"><button class="arrow prev" title="Imagem anterior" onclick="parentNav(-1)"><svg width="14" height="14" viewBox="0 0 16 16"><path d="M10 3L5 8L10 13" fill="none" stroke="currentColor" stroke-width="1.2"/></svg></button><button class="arrow next" title="Próxima imagem" onclick="parentNav(1)"><svg width="14" height="14" viewBox="0 0 16 16"><path d="M6 3L11 8L6 13" fill="none" stroke="currentColor" stroke-width="1.2"/></svg></button><div id="error">Imagem inválida ou formato não suportado</div></div><script>
 let s=1,r=0,x=0,y=0,drag=null,mode='fit';const p=document.querySelector('#photo'),stage=document.querySelector('#stage');
 let clipQueued=false,firstClip=true;
 function reportClip(){const q=p.getBoundingClientRect();chrome.webview.postMessage('clip:'+q.left+','+q.top+','+q.right+','+q.bottom+','+stage.clientWidth+','+stage.clientHeight)}
 function queueClip(){if(firstClip){firstClip=false;reportClip();return}if(clipQueued)return;clipQueued=true;requestAnimationFrame(()=>{clipQueued=false;reportClip()})}
 function draw(){p.style.transform=`translate(-50%,-50%) translate(${x}px,${y}px) rotate(${r}deg) scale(${s})`;chrome.webview.postMessage('state:'+p.naturalWidth+','+p.naturalHeight+','+Math.round(s*100));queueClip()}
 function fit(fill){drag=null;mode=fill?'fill':'fit';let w=r%180?p.naturalHeight:p.naturalWidth,h=r%180?p.naturalWidth:p.naturalHeight;if(!w||!h)return;s=(fill?Math.max:Math.min)(stage.clientWidth/w,stage.clientHeight/h);x=0;y=fill?0:(h*s-stage.clientHeight)/2;draw()}
 function setZoom(percent){mode='manual';s=Math.max(.01,Math.min(30,percent/100));x=y=0;draw()}
 function viewerCommand(c){if(c==='fit')fit(false);if(c==='fill')fit(true);if(c==='original'){mode='manual';s=1;x=y=0;draw()}if(c==='rotate'||c==='rotateleft'){r=(r+(c==='rotate'?90:270))%360;fit(false)}if(c==='in'||c==='out'){mode='manual';s=Math.max(.01,Math.min(30,s*(c==='in'?1.1:1/1.1)));draw()}}
 p.onload=()=>{fit(false);chrome.webview.postMessage('imageready')};p.onerror=()=>{chrome.webview.postMessage('imageerror');document.querySelector('#error').style.display='flex';p.style.display='none'};
 function viewerWheel(delta,cx,cy){mode='manual';let old=s;s=Math.max(.01,Math.min(30,s*(delta>0?1.1:1/1.1)));let px=cx-stage.clientWidth/2,py=cy-stage.clientHeight/2;x=px-(px-x)*s/old;y=py-(py-y)*s/old;draw()}
 stage.onwheel=e=>{e.preventDefault();viewerWheel(-e.deltaY,e.clientX,e.clientY)};
 stage.onpointerdown=e=>{if(e.target?.closest('button'))return;mode='manual';drag=[e.clientX-x,e.clientY-y];stage.setPointerCapture(e.pointerId)};stage.onpointermove=e=>{if(drag){x=e.clientX-drag[0];y=e.clientY-drag[1];draw()}};stage.onpointerup=()=>drag=null;stage.onpointercancel=()=>drag=null;
 function parentNav(n){chrome.webview.postMessage(n>0?'next':'prev')}
 function slides(){chrome.webview.postMessage('slides')}
 document.onkeydown=e=>{if(e.ctrlKey&&e.key==='0'){e.preventDefault();fit(false);return}let k=e.key==='F11'?'fullscreen':e.key==='Escape'?'escape':e.ctrlKey&&e.key.toLowerCase()==='o'?'open':e.ctrlKey&&e.key.toLowerCase()==='w'?'close':null;if(k){e.preventDefault();chrome.webview.postMessage('key:'+k);return}if(e.key==='ArrowRight')parentNav(1);if(e.key==='ArrowLeft')parentNav(-1)};onresize=()=>mode==='manual'?draw():fit(mode==='fill');
 </script></html>
 """;
}
