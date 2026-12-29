using System.IO;
using System.Runtime.InteropServices;
namespace RPMViewer.Services;
public static class FileNavigation
{
 public static string[] ReadFolder(string directory, bool imagesOnly, CancellationToken token)
 {
  var files=new List<string>();
  foreach(var path in Directory.EnumerateFiles(directory))
  {
   token.ThrowIfCancellationRequested();var kind=FileKinds.Kind(path);
   if(kind!=""&&(!imagesOnly||kind=="Imagens"))files.Add(path);
  }
  return files.OrderBy(p=>p,StringComparer.CurrentCultureIgnoreCase).ToArray();
 }
 // Media navigation follows Windows' natural filename order (for example, 2 before 10).
 public static bool IsVisualMedia(string path)=>FileKinds.Kind(path) is "Imagens" or "Vídeos";
 public static string[] ReadMediaFolder(string directory,CancellationToken token)
 {
  var files=new List<string>();
  foreach(var path in Directory.EnumerateFiles(directory))
  {
   token.ThrowIfCancellationRequested();var kind=FileKinds.Kind(path);
   if(kind is "Imagens" or "Vídeos")files.Add(path);
  }
  files.Sort((a,b)=>OperatingSystem.IsWindows()?StrCmpLogicalW(Path.GetFileName(a),Path.GetFileName(b)):StringComparer.CurrentCultureIgnoreCase.Compare(a,b));
  return files.ToArray();
 }
 public static string[] ReadAudioFolder(string directory,CancellationToken token)
 {
  var files=new List<string>();foreach(var path in Directory.EnumerateFiles(directory)){token.ThrowIfCancellationRequested();if(FileKinds.Kind(path)=="Áudios")files.Add(path);}
  files.Sort((a,b)=>OperatingSystem.IsWindows()?StrCmpLogicalW(Path.GetFileName(a),Path.GetFileName(b)):NaturalCompare(Path.GetFileName(a),Path.GetFileName(b)));return files.ToArray();
 }
 public static string SortLabel(string sort)=>sort switch{"Modified"=>"data de modificação","Created"=>"data de criação","Size"=>"tamanho","Type"=>"extensão",_=>"nome natural"};
 public static string[] SortVisualFiles(IEnumerable<string> paths,string sort,bool descending,CancellationToken token=default)
 {
  var rows=new List<(string Path,string Name,string Type,DateTime Modified,DateTime Created,long Size)>();
  foreach(var path in paths.Where(IsVisualMedia))
  {token.ThrowIfCancellationRequested();try{var info=new FileInfo(path);if(info.Exists)rows.Add((info.FullName,info.Name,info.Extension,info.LastWriteTimeUtc,info.CreationTimeUtc,info.Length));}catch(IOException){}catch(UnauthorizedAccessException){}}
  rows.Sort((a,b)=>
  {
   int result=sort switch{"Modified"=>a.Modified.CompareTo(b.Modified),"Created"=>a.Created.CompareTo(b.Created),"Size"=>a.Size.CompareTo(b.Size),"Type"=>StringComparer.OrdinalIgnoreCase.Compare(a.Type,b.Type),_=>0};
   if(result==0)result=OperatingSystem.IsWindows()?StrCmpLogicalW(a.Name,b.Name):NaturalCompare(a.Name,b.Name);
   if(result==0)result=StringComparer.OrdinalIgnoreCase.Compare(a.Name,b.Name);
   return descending?-Math.Sign(result):Math.Sign(result);
  });return rows.Select(r=>r.Path).ToArray();
 }
 public static int NaturalCompare(string a,string b)
 {
  int i=0,j=0;
  while(i<a.Length&&j<b.Length)
  {
   if(char.IsAsciiDigit(a[i])&&char.IsAsciiDigit(b[j]))
   {
    int startA=i,startB=j;while(i<a.Length&&char.IsAsciiDigit(a[i]))i++;while(j<b.Length&&char.IsAsciiDigit(b[j]))j++;
    var aa=a.AsSpan(startA,i-startA).TrimStart('0');var bb=b.AsSpan(startB,j-startB).TrimStart('0');
    int n=aa.Length.CompareTo(bb.Length);if(n==0)n=aa.CompareTo(bb,StringComparison.Ordinal);if(n!=0)return n;
   }
   else {int n=char.ToUpperInvariant(a[i]).CompareTo(char.ToUpperInvariant(b[j]));if(n!=0)return n;i++;j++;}
  }
  return (a.Length-i).CompareTo(b.Length-j);
 }
 public static string? NextFresh(string current,IReadOnlyList<string> oldFiles,IReadOnlyList<string> fresh,int direction,int missingPosition=0)
 {
  if(fresh.Count==0)return null;
  int found=-1;for(int i=0;i<fresh.Count;i++)if(fresh[i].Equals(current,StringComparison.OrdinalIgnoreCase)){found=i;break;}
  if(found>=0)return fresh.Count<2?null:fresh[(found+(direction<0?-1:1)+fresh.Count)%fresh.Count];
  int previous=missingPosition;for(int i=0;i<oldFiles.Count;i++)if(oldFiles[i].Equals(current,StringComparison.OrdinalIgnoreCase)){previous=i;break;}
  return fresh[Math.Clamp(previous+(direction<0?-1:0),0,fresh.Count-1)];
 }
 [DllImport("shlwapi.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
 static extern int StrCmpLogicalW(string left,string right);
 public static string? Neighbor(string current,IReadOnlyList<string> files,int direction)
 {
  if(files.Count<2)return null;var index=-1;
  for(var i=0;i<files.Count;i++)if(files[i].Equals(current,StringComparison.OrdinalIgnoreCase)){index=i;break;}
  if(index<0)return files[0];return files[(index+(direction<0?-1:1)+files.Count)%files.Count];
 }
}
