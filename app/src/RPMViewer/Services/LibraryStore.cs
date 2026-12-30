using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
namespace RPMViewer.Services;
public sealed record FolderOrderPreference(string Sort="Name",bool Descending=false);
public sealed class Preferences
{
 public List<string> Recent {get;set;} = new();
 public Dictionary<string,long> Positions {get;set;} = new(StringComparer.OrdinalIgnoreCase);

 public long CacheLimitMb {get;set;} = 512;
 public double VideoVolume {get;set;} = 50;
 public double? VideoVolumePercent {get;set;}
 public double VideoBrightnessPercent {get;set;} = 100;
 public bool AlwaysMaximized {get;set;} = true;
 public bool ShowFilmstrip {get;set;} = true;
 public bool FollowExplorerOrder {get;set;} = true;
 public Dictionary<string,FolderOrderPreference> FolderOrders {get;set;} = new(StringComparer.OrdinalIgnoreCase);
 public bool MediaDimBackdrop {get;set;} = true;
 public int ReferenceBackgroundVersion {get;set;}
 public double MediaDimPercent {get;set;} = 60;
 public bool MediaGlass {get;set;} = true;
 public bool MediaClearBackdrop {get;set;} = true;
 public double MediaTransparencyPercent {get;set;} = 98;
 public double MediaBackdropDim {get;set;} = .64;
 public double LastAudibleVolumePercent {get;set;} = 50;
 public bool VideoMuted {get;set;}
 public bool VideoLoop {get;set;} = true;
 public double VideoRate {get;set;} = 1;
 public double TextFontSize {get;set;} = 14;
 public bool TextWrap {get;set;}
 public bool BlockNetworkAds {get;set;} = true;
 public bool IntegratedOffice {get;set;} = true;
}
public static class FileKinds
{
 static readonly Dictionary<string,string[]> Types = new()
 {
  ["Imagens"] = new[]{".jpg",".jpeg",".png",".webp",".bmp",".gif",".tif",".tiff"},
  ["Vídeos"] = new[]{".mp4",".mkv",".mov",".avi",".webm"}, ["PDFs"] = new[]{".pdf"},
  ["Áudios"] = new[]{".mp3",".wav",".flac",".m4a",".aac",".ogg",".opus",".wma",".aif",".aiff"},
  ["Documentos"] = OfficeFormats.Writer,
  ["Código e texto"] = new[]{".js",".mjs",".cjs",".jsx",".ts",".tsx",".py",".pyw",".c",".cpp",".cc",".cxx",".h",".hpp",".cs",".java",".php",".rb",".go",".rs",".swift",".r",".jl",".html",".htm",".css",".scss",".sass",".less",".xml",".md",".markdown",".json",".jsonc",".yaml",".yml",".toml",".ini",".conf",".cfg",".sh",".bash",".zsh",".ps1",".psm1",".psd1",".txt",".log",".sql",".lua",".kt",".kts",".dart",".vue",".svelte",".dockerfile",".mk",".env",".gitignore",".bat",".cmd"},
  ["Planilhas"] = OfficeFormats.Calc, ["Apresentações"] = OfficeFormats.Impress
 };
 static readonly Dictionary<string,string> Extensions=Types.SelectMany(k=>k.Value.Select(ext=>(ext,k.Key))).ToDictionary(p=>p.ext,p=>p.Key,StringComparer.OrdinalIgnoreCase);
 public static string Kind(string path) => IsSpecialTextName(path)?"Código e texto":Extensions.TryGetValue(System.IO.Path.GetExtension(path),out var kind)?kind:"";
 static bool IsSpecialTextName(string path)
 {
  var name=System.IO.Path.GetFileName(path);
  return new[]{"Dockerfile","Containerfile","Makefile","GNUmakefile",".gitignore",".gitattributes",".editorconfig",".env","LICENSE"}.Contains(name,StringComparer.OrdinalIgnoreCase)||name.StartsWith("Dockerfile.",StringComparison.OrdinalIgnoreCase);
 }
 public static string DialogFilter=>"Arquivos compatíveis|"+string.Join(";",Extensions.Keys.Select(e=>"*"+e).Concat(new[]{"Dockerfile","Dockerfile.*","Containerfile","Makefile","GNUmakefile",".env",".editorconfig",".gitignore","LICENSE"}))+"|Todos os arquivos|*.*";
 public static string CodeFilter=>"Código, texto e configuração|"+string.Join(";",Types["Código e texto"].Select(e=>"*"+e).Concat(new[]{"Dockerfile","Dockerfile.*","Containerfile","Makefile","GNUmakefile",".env",".editorconfig",".gitignore","LICENSE","*.csv"}))+"|Todos os arquivos|*.*";
}
public sealed class LibraryStore
{
 public static readonly bool IsPortable=File.Exists(System.IO.Path.Combine(AppContext.BaseDirectory,"portable.flag"));
 public static readonly string Root=DataDirectory.Select(AppContext.BaseDirectory,IsPortable);
 public static readonly string Cache = System.IO.Path.Combine(Root,"Cache");
 readonly object gate = new();
 readonly string settingsPath;
 string baseline="";bool referenceProfilePending;
 public string? LastSaveError {get;private set;}
 public Preferences Settings {get;private set;} = new();
 public LibraryStore(string? directory=null)
 {
  settingsPath=System.IO.Path.Combine(directory??Root,"preferences.json");
  try
  {
   Directory.CreateDirectory(System.IO.Path.GetDirectoryName(settingsPath)!);
   if(File.Exists(settingsPath)&&new FileInfo(settingsPath).Length<=8*1024*1024)
    Settings=JsonSerializer.Deserialize<Preferences>(File.ReadAllText(settingsPath))??new();
  }
  catch(Exception e)when(e is IOException or JsonException or UnauthorizedAccessException or System.Security.SecurityException){AppLog.Write("Preferências inválidas ou indisponíveis; usando valores padrão.",e);}
  referenceProfilePending=Settings.ReferenceBackgroundVersion<2;Normalize();baseline=JsonSerializer.Serialize(Settings);
 }
 void Normalize()
 {
  Settings.Recent=(Settings.Recent??new()).Where(p=>!string.IsNullOrWhiteSpace(p)).Distinct(StringComparer.OrdinalIgnoreCase).Take(100).ToList();
  var positions=new Dictionary<string,long>(StringComparer.OrdinalIgnoreCase);
  foreach(var entry in (Settings.Positions??new()).TakeLast(1000))if(!string.IsNullOrWhiteSpace(entry.Key)&&entry.Value>=0)positions[entry.Key]=entry.Value;
  Settings.Positions=positions;Settings.CacheLimitMb=Math.Clamp(Settings.CacheLimitMb,16,16384);
  Settings.VideoVolume=double.IsFinite(Settings.VideoVolume)?Math.Clamp(Settings.VideoVolume,0,100):50;
  Settings.FolderOrders??=new(StringComparer.OrdinalIgnoreCase);
  if(Settings.ReferenceBackgroundVersion<2){if(Settings.ReferenceBackgroundVersion==0){Settings.MediaDimBackdrop=true;Settings.MediaGlass=true;}if(Settings.ReferenceBackgroundVersion==0||Settings.MediaDimPercent==85)Settings.MediaDimPercent=60;Settings.ReferenceBackgroundVersion=2;}
  Settings.MediaDimPercent=double.IsFinite(Settings.MediaDimPercent)?Math.Clamp(Settings.MediaDimPercent,20,95):60;
  Settings.MediaTransparencyPercent=double.IsFinite(Settings.MediaTransparencyPercent)?Math.Clamp(Settings.MediaTransparencyPercent,0,100):98;
  Settings.MediaBackdropDim=double.IsFinite(Settings.MediaBackdropDim)?Math.Clamp(Settings.MediaBackdropDim,.2,.85):.64;
  if(Settings.VideoVolumePercent is {} volume)Settings.VideoVolumePercent=PlaybackControls.Volume(volume);
  Settings.VideoBrightnessPercent=PlaybackControls.Brightness(Settings.VideoBrightnessPercent);
  Settings.LastAudibleVolumePercent=PlaybackControls.StartVolume(Settings.LastAudibleVolumePercent,50);
  if(!new[]{.5,.75,1,1.25,1.5,2}.Contains(Settings.VideoRate))Settings.VideoRate=1;
  Settings.TextFontSize=double.IsFinite(Settings.TextFontSize)?Math.Clamp(Settings.TextFontSize,9,32):14;
 }
 public void RefreshAudioPreferences()
 {
  lock(gate)
  {
   try
   {
    if(!File.Exists(settingsPath)||new FileInfo(settingsPath).Length>8*1024*1024)return;
    var before=JsonSerializer.Deserialize<Preferences>(baseline)??new();
    // Never replace a level that this viewer has changed but has not saved yet.
    if(Settings.VideoVolumePercent!=before.VideoVolumePercent||Settings.VideoVolume!=before.VideoVolume||Settings.VideoMuted!=before.VideoMuted||Settings.LastAudibleVolumePercent!=before.LastAudibleVolumePercent)return;
    var disk=JsonSerializer.Deserialize<Preferences>(File.ReadAllText(settingsPath));if(disk==null)return;
    Settings.VideoVolume=double.IsFinite(disk.VideoVolume)?Math.Clamp(disk.VideoVolume,0,100):50;
    Settings.VideoVolumePercent=disk.VideoVolumePercent is {} value?PlaybackControls.Volume(value):null;
    Settings.VideoMuted=disk.VideoMuted;
    Settings.LastAudibleVolumePercent=PlaybackControls.StartVolume(disk.LastAudibleVolumePercent,50);
    var snapshot=JsonNode.Parse(baseline)!.AsObject();
    snapshot[nameof(Preferences.VideoVolume)]=Settings.VideoVolume;
    snapshot[nameof(Preferences.VideoVolumePercent)]=Settings.VideoVolumePercent;
    snapshot[nameof(Preferences.VideoMuted)]=Settings.VideoMuted;
    snapshot[nameof(Preferences.LastAudibleVolumePercent)]=Settings.LastAudibleVolumePercent;
    baseline=snapshot.ToJsonString();
   }
   catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or JsonException)
   {AppLog.Write("Não foi possível reler o volume; mantendo o nível da sessão.",ex);}
  }
 }
 public bool Save()
 {
  lock(gate)
  {
   string temporary=settingsPath+"."+Guid.NewGuid().ToString("N")+".tmp";
   try
   {
    // Serialize writes between independent windows, merging only changes made in this window.
    var identity=Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Path.GetFullPath(settingsPath).ToUpperInvariant())));
    using var mutex=new Mutex(false,(OperatingSystem.IsWindows()?"Local\\":"")+"RPMViewer-Settings-"+identity);
    bool acquired=false;
    try
    {
     try{acquired=mutex.WaitOne(TimeSpan.FromSeconds(5));}catch(AbandonedMutexException){acquired=true;}
     if(!acquired)throw new IOException("Outra janela está salvando as preferências. Tente novamente.");
     var local=JsonNode.Parse(JsonSerializer.Serialize(Settings))!.AsObject();var previous=JsonNode.Parse(baseline)!.AsObject();
     JsonObject disk;
     try{var content=File.Exists(settingsPath)&&new FileInfo(settingsPath).Length<=8*1024*1024?File.ReadAllText(settingsPath):"{}";_ = JsonSerializer.Deserialize<Preferences>(content);disk=JsonNode.Parse(content) as JsonObject??new JsonObject();}
     catch(JsonException){disk=new JsonObject();}
     bool migrateProfile=referenceProfilePending&&(disk[nameof(Preferences.ReferenceBackgroundVersion)]?.GetValue<int>()??0)<2;
     foreach(var property in local)
     {
      bool profileField=migrateProfile&&property.Key is nameof(Preferences.ReferenceBackgroundVersion) or nameof(Preferences.MediaDimPercent) or nameof(Preferences.MediaDimBackdrop) or nameof(Preferences.MediaGlass);
      if(!profileField&&JsonNode.DeepEquals(property.Value,previous[property.Key])&&disk.ContainsKey(property.Key))continue;
      if(property.Key==nameof(Preferences.Recent))
      {
       var mine=property.Value!.Deserialize<List<string>>()!;var before=previous[property.Key]!.Deserialize<List<string>>()!;
       var others=disk[property.Key]?.Deserialize<List<string>>()??new();
       var removed=before.Except(mine,StringComparer.OrdinalIgnoreCase).ToHashSet(StringComparer.OrdinalIgnoreCase);
       var changed=mine.Where((item,index)=>before.FindIndex(x=>x.Equals(item,StringComparison.OrdinalIgnoreCase))!=index);
       disk[property.Key]=JsonSerializer.SerializeToNode(changed.Concat(others.Where(x=>!removed.Contains(x))).Concat(mine).Distinct(StringComparer.OrdinalIgnoreCase).Take(100).ToList());
      }
      else if(property.Key==nameof(Preferences.Positions))
      {
       var mine=property.Value!.AsObject();var before=previous[property.Key]!.AsObject();var others=disk[property.Key] as JsonObject??new JsonObject();
       foreach(var entry in mine)if(!JsonNode.DeepEquals(entry.Value,before[entry.Key]))others[entry.Key]=entry.Value?.DeepClone();
       foreach(var entry in before)if(!mine.ContainsKey(entry.Key))others.Remove(entry.Key);
       disk[property.Key]=others.DeepClone();
      }
      else disk[property.Key]=property.Value?.DeepClone();
     }
     File.WriteAllText(temporary,disk.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));File.Move(temporary,settingsPath,true);
     Settings=disk.Deserialize<Preferences>()??new();referenceProfilePending=false;Normalize();baseline=JsonSerializer.Serialize(Settings);LastSaveError=null;return true;
    }
    finally{if(acquired)mutex.ReleaseMutex();}
   }
   catch(Exception e)when(e is IOException or UnauthorizedAccessException or System.Security.SecurityException){LastSaveError=e.Message;AppLog.Write("Não foi possível salvar preferências.",e);return false;}
   finally{try{File.Delete(temporary);}catch(IOException){}catch(UnauthorizedAccessException){}}
  }
 }
 public void MarkRecent(string path) { Settings.Recent.RemoveAll(p=>p.Equals(path,StringComparison.OrdinalIgnoreCase)); Settings.Recent.Insert(0,path); Settings.Recent=Settings.Recent.Take(100).ToList(); Save(); }
 public static string Key(string path)
 {
  var f=new FileInfo(path);
  return Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes($"v1|{f.FullName}|{f.Length}|{f.LastWriteTimeUtc.Ticks}")));
 }
 public void TrimCache(bool all=false)
 {
  var files=new DirectoryInfo(Cache).EnumerateFiles("*",SearchOption.AllDirectories).OrderBy(f=>f.LastWriteTimeUtc).ToList();
  long total=files.Sum(f=>f.Length), limit=all?0:Settings.CacheLimitMb*1024*1024;
  foreach(var f in files) { if(total<=limit) break; try{long n=f.Length; f.Delete(); total-=n;}catch(IOException){}catch(UnauthorizedAccessException){} }
 }
}
