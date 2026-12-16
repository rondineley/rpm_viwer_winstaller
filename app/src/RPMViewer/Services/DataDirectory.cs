using System.IO;
using System.Security.Cryptography;
using System.Text;
namespace RPMViewer.Services;
public static class DataDirectory
{
 public static string Select(string applicationFolder,bool portable)
 {
  string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
  string fallback=Path.Combine(local,"RPMViewer",portable?"Portable-"+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(applicationFolder)))[..12]:"Dados");
  var candidates=portable?new[]{Path.Combine(applicationFolder,"Dados"),fallback,Path.Combine(Path.GetTempPath(),"RPMViewer","Dados")}:new[]{Path.Combine(local,"RPMViewer"),Path.Combine(Path.GetTempPath(),"RPMViewer","Dados")};
  foreach(var candidate in candidates)
  {
   string probe=Path.Combine(candidate,"write-"+Guid.NewGuid().ToString("N")+".tmp");
   try
   {
    Directory.CreateDirectory(Path.Combine(candidate,"Cache"));
    using(var stream=new FileStream(probe,FileMode.CreateNew,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose))stream.WriteByte(0);
    return candidate;
   }
   catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or System.Security.SecurityException){AppLog.Write("Diretório de dados indisponível; tentando alternativa.",ex);}
  }
  throw new IOException("Nenhuma pasta gravável está disponível para os dados do RPM Viewer.");
 }
}
