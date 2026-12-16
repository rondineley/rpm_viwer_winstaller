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
 public static string[] ReadMediaFolder(string directory,CancellationToken token)
 {
  var files=new List<string>();
  foreach(var path in Directory.EnumerateFiles(directory))
  {
   token.ThrowIfCancellationRequested();var kind=FileKinds.Kind(path);
   if(kind is "Imagens" or "Vídeos" or "Áudios")files.Add(path);
  }
  files.Sort((a,b)=>OperatingSystem.IsWindows()?StrCmpLogicalW(Path.GetFileName(a),Path.GetFileName(b)):StringComparer.CurrentCultureIgnoreCase.Compare(a,b));
  return files.ToArray();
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
