using Microsoft.Web.WebView2.Core;
namespace RPMViewer.Services;
public static class BrowserEnvironment
{
 static Task<CoreWebView2Environment>? environment;
 static Task<CoreWebView2Environment>? internet;
 public static async Task<CoreWebView2Environment> GetInternetAsync(CancellationToken token)
 {
  if(internet==null||internet.IsFaulted||internet.IsCanceled)internet=CreateInternetAsync();
  return await internet.WaitAsync(token);
 }
 static async Task<CoreWebView2Environment> CreateInternetAsync()
 {
  var runtime=await WebRuntime.PrepareAsync(CancellationToken.None);
  return await CoreWebView2Environment.CreateAsync(runtime,System.IO.Path.Combine(LibraryStore.Root,"WebView2-Internet"),new CoreWebView2EnvironmentOptions("--autoplay-policy=no-user-gesture-required"){ScrollBarStyle=CoreWebView2ScrollbarStyle.FluentOverlay});
 }
 public static async Task<CoreWebView2Environment> GetAsync(CancellationToken token)
 {
  // Called only on the WPF dispatcher. A cancelled file must not cancel initialization for another file.
  if(environment==null||environment.IsFaulted||environment.IsCanceled)environment=CreateAsync();
  return await environment.WaitAsync(token);
 }
 static async Task<CoreWebView2Environment> CreateAsync()
 {
  var data=System.IO.Path.Combine(LibraryStore.Root,"WebView2");
  var options=new CoreWebView2EnvironmentOptions("--disable-background-networking"){ScrollBarStyle=CoreWebView2ScrollbarStyle.FluentOverlay};
  try
  {
   if(!string.IsNullOrEmpty(CoreWebView2Environment.GetAvailableBrowserVersionString()))
    return await CoreWebView2Environment.CreateAsync(null,System.IO.Path.Combine(LibraryStore.Root,"WebView2-System"),options);
  }
  catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("WebView2 instalado indisponível; tentando pacote local.",ex);}
  try
  {
   var runtime=await WebRuntime.PrepareAsync(CancellationToken.None);
   return await CoreWebView2Environment.CreateAsync(runtime,data,options);
  }
  catch(Exception ex)when(ex is not OutOfMemoryException&&WebRuntime.BundledPath!=null)
  {
   AppLog.Write("Runtime incluído indisponível; tentando runtime já instalado.",ex);
   return await CoreWebView2Environment.CreateAsync(null,data,options);
  }
 }
}
