using System.IO;
namespace RPMViewer.Services;
public static class AppLog
{
 static readonly object gate=new();
 public static string PathName=>Path.Combine(Path.GetTempPath(),"RPMViewer","Inicializacao.log");
 public static void Write(string message,Exception? error=null)
 {
  try
  {
   lock(gate)
   {
    Directory.CreateDirectory(Path.GetDirectoryName(PathName)!);
    if(File.Exists(PathName)&&new FileInfo(PathName).Length>256*1024)File.Move(PathName,PathName+".anterior",true);
    File.AppendAllText(PathName,$"{DateTimeOffset.Now:O} {message}\n{(error==null?"":error+"\n")}");
   }
  }
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or System.Security.SecurityException){}
 }
}
