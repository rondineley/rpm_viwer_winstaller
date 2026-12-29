using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using RPMViewer.Services;
namespace RPMViewer;
public static class Program
{
 [DllImport("user32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)] static extern int MessageBoxW(IntPtr window,string text,string caption,uint type);
 [STAThread]
 public static int Main()
 {
  var arguments=Environment.GetCommandLineArgs().Skip(1).ToArray();
  if(arguments.FirstOrDefault()=="--webview-ready")return IsWebViewReady()?0:1;
  if(arguments.FirstOrDefault()=="--thumbnail"){try{return ThumbnailWorker.Run(arguments);}catch{return 1;}}
  ExplorerFolderOrder.CaptureOrigin();
  AppLog.Write($"Iniciando RPM Viewer {typeof(Program).Assembly.GetName().Version}; SO={Environment.OSVersion}; arquitetura={RuntimeInformation.ProcessArchitecture}");
  AppDomain.CurrentDomain.UnhandledException+=(_,e)=>AppLog.Write("Falha não tratada.",e.ExceptionObject as Exception);
  TaskScheduler.UnobservedTaskException+=(_,e)=>{AppLog.Write("Falha em tarefa de segundo plano.",e.Exception);e.SetObserved();};
  try{StartupRecovery.Begin();return RunApplication();}
  catch(Exception ex)
  {
   StartupRecovery.Complete();
   AppLog.Write("Falha antes de exibir a janela.",ex);
   try{MessageBoxW(IntPtr.Zero,"O RPM Viewer não conseguiu iniciar.\n\n"+ex.GetBaseException().Message+"\n\nRegistro local:\n"+AppLog.PathName,"RPM Viewer — erro de inicialização",0x10);}catch{}
   return 1;
  }
 }
 [MethodImpl(MethodImplOptions.NoInlining)] static bool IsWebViewReady()
 {
  try{return !string.IsNullOrWhiteSpace(Microsoft.Web.WebView2.Core.CoreWebView2Environment.GetAvailableBrowserVersionString(WebRuntime.BundledPath));}catch{return false;}
 }
 // Isolate WPF loading so resource/XAML initialization failures reach the outer handler.
 [MethodImpl(MethodImplOptions.NoInlining)] static int RunApplication()
 {
  if(StartupRecovery.SafeMode)System.Windows.Media.RenderOptions.ProcessRenderMode=System.Windows.Interop.RenderMode.SoftwareOnly;
  var app=new App();app.InitializeComponent();return app.Run();
 }
}
