using System.Diagnostics;
using System.IO;
using LibVLCSharp.Shared;
namespace RPMViewer.Services;
public static class VideoEngine
{
 static readonly object gate=new();static Task<LibVLC>? engine;
 public static Task<LibVLC> GetAsync()
 {
  lock(gate)
  {
   if(engine==null||engine.IsFaulted||engine.IsCanceled)engine=Task.Run(Create);
   return engine;
  }
 }
 static LibVLC Create()
 {
  var watch=Stopwatch.StartNew();var native=Path.Combine(AppContext.BaseDirectory,"libvlc","win-x64");Core.Initialize(native);
  var options=new[]{"--ignore-config","--no-video-title-show","--no-metadata-network-access","--no-lua","--no-equalizer-2pass"};
  string plugins=Path.Combine(native,"plugins"),cache=Path.Combine(plugins,"plugins.dat");var core=new FileInfo(Path.Combine(native,"libvlccore.dll"));string key=core.Length+"|"+core.LastWriteTimeUtc.Ticks;
  string marker=Path.Combine(LibraryStore.Root,"vlc-cache.ready");bool valid=false;
  try
  {
   valid=File.Exists(cache)&&new FileInfo(cache).Length>64&&File.Exists(marker)&&File.ReadAllText(marker)==key;
   // If no verified cache exists, let this one instance use VLC's normal
   // discovery and cache handling. Do not start a second engine just to scan.
  }
  catch(Exception ex)when(ex is IOException or UnauthorizedAccessException){AppLog.Write("Cache de plugins não gravável; usando descoberta normal.",ex);}
  var result=new LibVLC(valid?options.Concat(new[]{"--plugins-cache","--no-plugins-scan"}).ToArray():options);
  AppLog.Write($"Vídeo: motor pronto em {watch.ElapsedMilliseconds} ms; cache={valid}.");return result;
 }
 public static async void Warmup(){try{await GetAsync();}catch(Exception ex){AppLog.Write("Pré-carregamento de vídeo indisponível.",ex);}}
}
