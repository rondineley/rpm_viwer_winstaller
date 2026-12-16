using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace RPMViewer.Services;

public sealed record TextWriteOptions(Encoding? Encoding=null,string? NewLine=null,bool? WriteBom=null,
 bool Overwrite=false,bool KeepBackup=false,byte[]? ExpectedDestinationHash=null);

// Text only: this class never evaluates, renders or executes file content.
public sealed class TextDocument
{
 public const long MaximumBytes = 20 * 1024 * 1024;
 public string Path { get; private set; }
 public string Text { get; private set; }
 public Encoding Encoding { get; private set; }
 public string NewLine { get; private set; }
 public bool HasBom { get; private set; }
 byte[] fingerprint;
 TextDocument(string path, string text, Encoding encoding, string newline, bool bom, byte[] hash)
 { Path=path;Text=text;Encoding=encoding;NewLine=newline;HasBom=bom;fingerprint=hash; }
 public static TextDocument Load(string path, CancellationToken token, bool windows1252=false)
 {
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
  using var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
  if(input.Length>MaximumBytes)throw new IOException("O editor aceita arquivos de texto de até 20 MB. Use um editor especializado para arquivos maiores.");
  token.ThrowIfCancellationRequested();var bytes=new byte[(int)input.Length];input.ReadExactly(bytes);token.ThrowIfCancellationRequested();
  Encoding encoding;int skip=0;
  if(bytes.AsSpan().StartsWith(new byte[]{0xff,0xfe,0,0})){encoding=new UTF32Encoding(false,true,true);skip=4;}
  else if(bytes.AsSpan().StartsWith(new byte[]{0,0,0xfe,0xff})){encoding=new UTF32Encoding(true,true,true);skip=4;}
  else if(bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})){encoding=new UTF8Encoding(true,true);skip=3;}
  else if(bytes.AsSpan().StartsWith(new byte[]{0xff,0xfe})){encoding=new UnicodeEncoding(false,true,true);skip=2;}
  else if(bytes.AsSpan().StartsWith(new byte[]{0xfe,0xff})){encoding=new UnicodeEncoding(true,true,true);skip=2;}
  else encoding=windows1252?Encoding.GetEncoding(1252,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback):new UTF8Encoding(false,true);
  string text;
  try{text=encoding.GetString(bytes,skip,bytes.Length-skip);}
  catch(DecoderFallbackException){throw new IOException("O arquivo não é UTF-8 válido. Use ‘Reabrir como Windows-1252’ se for um texto antigo. O conteúdo não foi alterado.");}
  if(text.Any(c=>c=='\0'||(c<32&&c is not '\r' and not '\n' and not '\t' and not '\f')))throw new IOException("O conteúdo parece binário. Não será aberto para edição de texto.");
  var newline=text.Contains("\r\n")?"\r\n":text.Contains('\n')?"\n":text.Contains('\r')?"\r":"\r\n";
  return new TextDocument(System.IO.Path.GetFullPath(path),text,encoding,newline,skip>0,SHA256.HashData(bytes));
 }
 public static byte[] FileHash(string path){using var stream=File.OpenRead(path);return SHA256.HashData(stream);}
 public void Save(string text, string? destination=null,TextWriteOptions? options=null)
 {
  options??=new();var encoding=options.Encoding??Encoding;var newline=options.NewLine??NewLine;var bom=options.WriteBom??HasBom;
  if(newline is not "\r\n" and not "\n" and not "\r")throw new ArgumentException("Quebra de linha inválida.");
  var target=System.IO.Path.GetFullPath(destination??Path);
  bool same=string.Equals(target,Path,StringComparison.OrdinalIgnoreCase);
  // Normalize newly inserted lines to the original file's line-ending convention.
  var normalized=text.Replace("\r\n","\n").Replace('\r','\n').Replace("\n",newline);
  var body=encoding.GetBytes(normalized);var preamble=bom?encoding.GetPreamble():Array.Empty<byte>();
  if((long)body.Length+preamble.Length>MaximumBytes)throw new IOException("O texto ultrapassa o limite de 20 MB.");
  var temporary=target+".rpm-"+Guid.NewGuid().ToString("N")+".tmp";
  try
  {
   using(var output=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
   {output.Write(preamble);output.Write(body);output.Flush(true);}
   if(same||(options.Overwrite&&File.Exists(target)))
   {
    // Deny concurrent writers while checking and replacing the original.
    using var guard=new FileStream(target,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete);
    var expected=same?fingerprint:options.ExpectedDestinationHash;
    if(expected==null||!CryptographicOperations.FixedTimeEquals(SHA256.HashData(guard),expected))throw new IOException("O arquivo foi alterado por outro programa. Use ‘Salvar como’ para preservar suas alterações em outra cópia.");
    var backup=options.KeepBackup?target+".rpm-backup-"+Guid.NewGuid().ToString("N")+".bak":null;
    File.Replace(temporary,target,backup);
   }
   else File.Move(temporary,target,false); // Save As deliberately does not overwrite another file.
   Path=target;Text=normalized;Encoding=encoding;NewLine=newline;HasBom=preamble.Length>0;
   fingerprint=SHA256.HashData(preamble.Concat(body).ToArray());
  }
  finally{if(File.Exists(temporary))File.Delete(temporary);}
 }
}
