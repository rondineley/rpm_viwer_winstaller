using System.IO;
using System.Text;
using System.Windows;
namespace RPMViewer.Services;
public static class DroppedLink
{
 public static bool TryRead(IDataObject data,out InternetMedia? media)
 {
  media=null;
  try
  {
   foreach(var format in new[]{"UniformResourceLocatorW","UniformResourceLocator",DataFormats.UnicodeText,DataFormats.Text,"text/x-moz-url"})
   {
    if(!data.GetDataPresent(format))continue;var value=data.GetData(format);
    string? text=value as string;
    if(value is MemoryStream stream&&stream.Length<=65536)
    {var bytes=stream.ToArray();text=((format=="UniformResourceLocatorW"||format=="text/x-moz-url")?Encoding.Unicode:Encoding.UTF8).GetString(bytes).TrimEnd('\0');}
    if(InternetMedia.TryParse(text,out media))return true;
   }
   if(data.GetDataPresent(DataFormats.Html)&&data.GetData(DataFormats.Html) is string html)return InternetMedia.TryHtml(html,out media);
  }
  catch(Exception ex)when(ex is System.Runtime.InteropServices.COMException or IOException or ArgumentException or NotSupportedException or System.Text.RegularExpressions.RegexMatchTimeoutException){}
  return false;
 }
 public static bool TryShortcut(string path,out InternetMedia? media)
 {
  media=null;if(!Path.GetExtension(path).Equals(".url",StringComparison.OrdinalIgnoreCase)||new FileInfo(path).Length>65536)return false;
  var url=File.ReadLines(path).FirstOrDefault(l=>l.StartsWith("URL=",StringComparison.OrdinalIgnoreCase));
  return url!=null&&InternetMedia.TryParse(url[4..],out media);
 }
}
