using System.Windows;
using RPMViewer.Services;
namespace RPMViewer;
public partial class App : Application
{
 protected override void OnExit(ExitEventArgs e){FilmstripThumbnails.StopWorkers();base.OnExit(e);}
 protected override void OnStartup(StartupEventArgs e)
 {
  base.OnStartup(e);
  ShutdownMode=ShutdownMode.OnMainWindowClose;
  System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
  DispatcherUnhandledException += (_, args) => { AppLog.Write("Falha na interface.",args.Exception);MessageBox.Show("Não foi possível concluir a operação.\n" + args.Exception.GetBaseException().Message+"\n\nRegistro local: "+AppLog.PathName, "RPM Viewer"); args.Handled = true;if(MainWindow?.IsVisible!=true)Shutdown(1); };
  try
  {
  var window=new MainWindow();MainWindow=window;
  // Subscribe BEFORE Show: Explorer's quoted "%1" argument must be ready at first load.
  if (e.Args.Length > 0)
  {
   var path=e.Args[0];
   window.Loaded += async (_, _) => await window.OpenAsync(path);
  }
  window.Show();

  }
  catch(Exception ex){StartupRecovery.Complete();AppLog.Write("Falha na criação ou exibição da janela.",ex);MessageBox.Show("Não foi possível iniciar o RPM Viewer.\n\n"+ex.GetBaseException().Message+"\n\nRegistro local: "+AppLog.PathName,"RPM Viewer");Shutdown(1);}
 }
}
