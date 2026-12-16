using System.Buffers.Binary;
using System.IO;
using System.Text;
namespace RPMViewer.Services;

// Read-only, bounded extraction; unsupported tag variants can use VLC's local parser.
public static class AlbumArtReader
{
 public const int Limit=20*1024*1024;
 public static byte[]? Embedded(string path,CancellationToken token)
 {
  using var input=File.OpenRead(path);Span<byte> header=stackalloc byte[10];
  if(input.Read(header)<10)return null;token.ThrowIfCancellationRequested();
  if(header[..3].SequenceEqual("ID3"u8)&&header[3] is 3 or 4)
  {
   int version=header[3],length=Sync(header[6..10]);if(length<0||length>32*1024*1024||length>input.Length-10||(header[5]&0x80)!=0)return null;
   var data=new byte[length];input.ReadExactly(data);int offset=0;
   if((header[5]&0x40)!=0){if(data.Length<4)return null;offset=version==4?Sync(data.AsSpan(0,4)):4+Big(data.AsSpan(0,4));}
   while(offset>=0&&offset+10<=data.Length)
   {
    token.ThrowIfCancellationRequested();var frame=data.AsSpan(offset,10);int size=version==4?Sync(frame[4..8]):Big(frame[4..8]);
    if(size<=0||size>data.Length-offset-10)break;
    if(frame[..4].SequenceEqual("APIC"u8)&&frame[8]==0&&frame[9]==0){var picture=Apic(data.AsSpan(offset+10,size));if(picture!=null)return picture;}
    offset+=10+size;
   }
  }
  else if(header[..4].SequenceEqual("fLaC"u8))
  {
   input.Position=4;var block=new byte[4];long inspected=0;
   while(input.Position+4<=input.Length&&inspected<32*1024*1024)
   {
    token.ThrowIfCancellationRequested();input.ReadExactly(block);int length=(block[1]<<16)|(block[2]<<8)|block[3];if(length>input.Length-input.Position)return null;inspected+=length;
    if((block[0]&127)==6&&length<=Limit+65536){var data=new byte[length];input.ReadExactly(data);var picture=FlacPicture(data);if(picture!=null)return picture;}
    else input.Position+=length;
    if((block[0]&128)!=0)break;
   }
  }
  return null;
 }
 static byte[]? Apic(ReadOnlySpan<byte> data)
 {
  if(data.Length<4)return null;int encoding=data[0],mimeEnd=data[1..].IndexOf((byte)0);if(mimeEnd<0)return null;int pos=1+mimeEnd+2;
  if(pos>=data.Length)return null;
  if(encoding is 1 or 2){while(pos+1<data.Length&&(data[pos]!=0||data[pos+1]!=0))pos+=2;pos+=2;}
  else{int end=data[pos..].IndexOf((byte)0);if(end<0)return null;pos+=end+1;}
  return pos<data.Length&&data.Length-pos<=Limit?data[pos..].ToArray():null;
 }
 static byte[]? FlacPicture(ReadOnlySpan<byte> data)
 {
  int pos=4;if(!Skip(data,ref pos)||!Skip(data,ref pos)||pos>data.Length-20)return null;pos+=16;int size=Big(data.Slice(pos,4));pos+=4;
  return size>0&&size<=Limit&&size<=data.Length-pos?data.Slice(pos,size).ToArray():null;
 }
 static bool Skip(ReadOnlySpan<byte> data,ref int pos){if(pos>data.Length-4)return false;int size=Big(data.Slice(pos,4));pos+=4;if(size<0||size>data.Length-pos)return false;pos+=size;return true;}
 static int Big(ReadOnlySpan<byte> b)=>BinaryPrimitives.ReadInt32BigEndian(b);
 static int Sync(ReadOnlySpan<byte> b)=>b.Length==4&&(b[0]|b[1]|b[2]|b[3])<128?(b[0]<<21)|(b[1]<<14)|(b[2]<<7)|b[3]:-1;
 public static string? Folder(string path)
 {
  var directory=Path.GetDirectoryName(path);if(directory==null)return null;
  var stems=new[]{Path.GetFileNameWithoutExtension(path),"cover","folder","front","capa"};
  foreach(var stem in stems)foreach(var ext in new[]{".jpg",".jpeg",".png"})
  {
   var candidate=Path.Combine(directory,stem+ext);if(File.Exists(candidate)&&new FileInfo(candidate).Length<=Limit)return candidate;
  }
  // Match Windows-style case-insensitive names when checked on another platform.
  return Directory.EnumerateFiles(directory).FirstOrDefault(p=>stems.Any(s=>Path.GetFileNameWithoutExtension(p).Equals(s,StringComparison.OrdinalIgnoreCase))&&new[]{".jpg",".jpeg",".png"}.Contains(Path.GetExtension(p),StringComparer.OrdinalIgnoreCase)&&new FileInfo(p).Length<=Limit);
 }
}
