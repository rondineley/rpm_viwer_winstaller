using System.IO;
using System.Text;
namespace RPMViewer.Services;
public static class ThumbnailText
{
 public static string Read(string path)
 {
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
  string ReadWith(Encoding encoding){using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);using var reader=new StreamReader(file,encoding,true,4096);char[] buffer=new char[16384];int count=reader.ReadBlock(buffer,0,buffer.Length);return new string(buffer,0,count);}
  string text;try{text=ReadWith(new UTF8Encoding(false,true));}catch(DecoderFallbackException){text=ReadWith(Encoding.GetEncoding(1252));}
  if(text.Contains('\0')||text.Count(c=>char.IsControl(c)&&c is not '\r' and not '\n' and not '\t')>Math.Max(2,text.Length/50))throw new InvalidDataException("O conteúdo não é texto legível.");
  return string.Join("\n",text.Replace("\r\n","\n").Replace('\r','\n').Split('\n').Take(32).Select(x=>x.Length>100?x[..100]:x));
 }
}
