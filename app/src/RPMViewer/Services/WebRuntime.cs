using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
namespace RPMViewer.Services;
public static class WebRuntime
{
 public static string? BundledPath
 {
  get{var path=Path.Combine(AppContext.BaseDirectory,"WebView2Runtime");return File.Exists(Path.Combine(path,"msedgewebview2.exe"))?path:null;}
 }
 public static async Task<string?> PrepareAsync(CancellationToken token)
 {
  var path=BundledPath;if(path==null)return null;
  foreach(var component in new[]{"msedgewebview2.exe","msedge.dll","msedge_elf.dll"})PeFile.Validate(Path.Combine(path,component));
  // Microsoft requires these two read/execute ACLs for unpackaged Fixed Runtime on Windows 10.
  // Only the runtime directory shipped with this application is touched; no system ACLs or Registry changes.
  if(OperatingSystem.IsWindowsVersionAtLeast(10)&&!OperatingSystem.IsWindowsVersionAtLeast(10,0,22000))
  {
   Directory.CreateDirectory(LibraryStore.Root);
   var key=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path)));
   var marker=Path.Combine(LibraryStore.Root,"runtime-access-"+key+".ready");
   if(!File.Exists(marker))
   {
    foreach(var sid in new[]{"*S-1-15-2-2:(OI)(CI)(RX)","*S-1-15-2-1:(OI)(CI)(RX)"})
    {
     var start=new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"icacls.exe")){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
     start.ArgumentList.Add(path);start.ArgumentList.Add("/grant");start.ArgumentList.Add(sid);
     using var process=Process.Start(start)??throw new IOException("Não foi possível preparar o leitor portátil.");
     var output=process.StandardOutput.ReadToEndAsync();var error=process.StandardError.ReadToEndAsync();
     using var timeout=CancellationTokenSource.CreateLinkedTokenSource(token);timeout.CancelAfter(TimeSpan.FromSeconds(30));
     try{await process.WaitForExitAsync(timeout.Token);}catch(OperationCanceledException){try{process.Kill(true);}catch{}throw;}
     await Task.WhenAll(output,error);
     if(process.ExitCode!=0)throw new IOException("Não foi possível conceder acesso de leitura ao runtime portátil. Extraia o ZIP para uma pasta local gravável em disco NTFS e tente novamente.");
    }
    await File.WriteAllTextAsync(marker,"Read/execute access configured for bundled runtime only.",token);
   }
  }
  return path;
 }
}
