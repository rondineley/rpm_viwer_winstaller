using System.IO;
namespace RPMViewer.Services;
public static class StartupRecovery
{
 public static bool SafeMode {get;private set;}
 static string Prefix=>"startup-"+LibraryIdentity()+"-"+typeof(StartupRecovery).Assembly.GetName().Version+"-";
 static string Marker=>Path.Combine(Path.GetTempPath(),"RPMViewer",Prefix+Environment.ProcessId+".pending");
 static string LibraryIdentity()=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(AppContext.BaseDirectory)))[..12];
 public static void Begin()
 {
  try
  {
   var directory=Path.GetDirectoryName(Marker)!;
   if(Directory.Exists(directory))foreach(var marker in Directory.EnumerateFiles(directory,Prefix+"*.pending"))
   {
    bool alive=false;
    if(int.TryParse(File.ReadAllText(marker),out var pid))
     try{using var process=System.Diagnostics.Process.GetProcessById(pid);alive=!process.HasExited;}catch(ArgumentException){}catch(System.ComponentModel.Win32Exception){}
    if(!alive){SafeMode=true;try{File.Delete(marker);}catch(IOException){}}
   }
   Directory.CreateDirectory(Path.GetDirectoryName(Marker)!);File.WriteAllText(Marker,Environment.ProcessId.ToString());
  }
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){AppLog.Write("Não foi possível criar o marcador de inicialização.",ex);}
 }
 public static void Complete(){try{if(File.Exists(Marker)&&File.ReadAllText(Marker)==Environment.ProcessId.ToString())File.Delete(Marker);}catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){AppLog.Write("Não foi possível finalizar o marcador de inicialização.",ex);}}
}
