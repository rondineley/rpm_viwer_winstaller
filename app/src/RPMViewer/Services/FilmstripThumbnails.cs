using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Media.Imaging;
namespace RPMViewer.Services;
internal static class FilmstripThumbnails
{
 static readonly System.Collections.Concurrent.ConcurrentDictionary<int,Process> children=new();
 public static void StopWorkers(){foreach(var child in children.Values)try{child.Kill(true);}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}}
 static int completed;
 static readonly SemaphoreSlim slots=new(2);static readonly object gate=new();
 static readonly Dictionary<string,BitmapSource> memory=new();static readonly Queue<string> order=new();
 public static async Task<BitmapSource?> GetAsync(string path,CancellationToken token)
 {
  await slots.WaitAsync(token);
  try
  {
   return await Task.Run(async()=>
   {
    token.ThrowIfCancellationRequested();var info=new FileInfo(path);if(!info.Exists)return null;
    var key=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{info.FullName}|{info.Length}|{info.LastWriteTimeUtc.Ticks}|160")));
    lock(gate)if(memory.TryGetValue(key,out var hit))return hit;
    string cache=Path.Combine(LibraryStore.Cache,"Filmstrip");Directory.CreateDirectory(cache);string cached=Path.Combine(cache,key+".png");
    if(!File.Exists(cached))
    {
     string work=Path.Combine(ThumbnailWorker.WorkRoot(),Guid.NewGuid().ToString());Directory.CreateDirectory(work);
     try
     {
      string output=Path.Combine(work,"thumbnail.png");var start=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,CreateNoWindow=true};
      foreach(var argument in new[]{"--thumbnail",path,output,"160"})start.ArgumentList.Add(argument);
      using var child=Process.Start(start);if(child==null)return null;children[child.Id]=child;
      using var timeout=CancellationTokenSource.CreateLinkedTokenSource(token);timeout.CancelAfter(TimeSpan.FromSeconds(7));
      try{await child.WaitForExitAsync(timeout.Token);}catch(OperationCanceledException){try{child.Kill(true);}catch(InvalidOperationException){}try{await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(1));}catch(Exception ex)when(ex is TimeoutException or InvalidOperationException){}throw;}finally{children.TryRemove(child.Id,out _);}
      if(child.ExitCode!=0||!File.Exists(output)||new FileInfo(output).Length>1024*1024)return null;
      File.Move(output,cached,true);
     }
     finally{try{Directory.Delete(work,true);}catch(IOException){}catch(UnauthorizedAccessException){}}
    }
    using var input=new FileStream(cached,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
    var decoder=BitmapDecoder.Create(input,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);var bitmap=decoder.Frames[0];
    if(bitmap.PixelWidth>512||bitmap.PixelHeight>512)return null;bitmap.Freeze();
    lock(gate){if(!memory.ContainsKey(key)){memory[key]=bitmap;order.Enqueue(key);while(order.Count>128)memory.Remove(order.Dequeue());}}
    // Cache is app-owned, never a source directory. Periodic cleanup is outside the UI thread.
    if(Interlocked.Increment(ref completed)%32==0)Trim(cache);return (BitmapSource)bitmap;
   },token);
  }
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or NotSupportedException or System.Runtime.InteropServices.COMException or OperationCanceledException or InvalidOperationException){return null;}
  finally{slots.Release();}
 }
 static void Trim(string directory)
 {
  try{var files=new DirectoryInfo(directory).EnumerateFiles("*.png").OrderByDescending(f=>f.LastWriteTimeUtc).ToArray();long used=0;foreach(var file in files){used+=file.Length;if(used>64L*1024*1024)try{file.Delete();}catch(IOException){}catch(UnauthorizedAccessException){}}}
  catch(IOException){}catch(UnauthorizedAccessException){}
 }
}
