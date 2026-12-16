using System.Buffers.Binary;
using System.Text;
using RPMViewer.Services;
static class AlbumArtChecks
{
 public static void Run(string root,Action<bool,string> check)
 {
  var directory=Path.Combine(root,"capas");Directory.CreateDirectory(directory);var image=new byte[]{255,216,255,224,1,2,3,255,217};
  byte[] Big(int value){var b=new byte[4];BinaryPrimitives.WriteInt32BigEndian(b,value);return b;}
  byte[] Sync(int v)=>new[]{(byte)(v>>21&127),(byte)(v>>14&127),(byte)(v>>7&127),(byte)(v&127)};
  var payload=new byte[]{0}.Concat(Encoding.ASCII.GetBytes("image/jpeg\0")).Concat(new byte[]{3,0}).Concat(image).ToArray();
  foreach(var version in new[]{3,4})
  {
   var frame=Encoding.ASCII.GetBytes("APIC").Concat(version==4?Sync(payload.Length):Big(payload.Length)).Concat(new byte[2]).Concat(payload).ToArray();
   var tag=Encoding.ASCII.GetBytes("ID3").Concat(new byte[]{(byte)version,0,0}).Concat(Sync(frame.Length)).Concat(frame).ToArray();var path=Path.Combine(directory,"música"+version+".mp3");File.WriteAllBytes(path,tag);
   check(AlbumArtReader.Embedded(path,CancellationToken.None)?.SequenceEqual(image)==true,"Extrai capa MP3 ID3v2."+version);
   check(File.ReadAllBytes(path).SequenceEqual(tag),"Leitura da capa preserva MP3 original v"+version);
  }
  var picture=Big(3).Concat(Big(10)).Concat(Encoding.ASCII.GetBytes("image/jpeg")).Concat(Big(0)).Concat(Big(100)).Concat(Big(100)).Concat(Big(24)).Concat(Big(0)).Concat(Big(image.Length)).Concat(image).ToArray();
  var flac=Encoding.ASCII.GetBytes("fLaC").Concat(new byte[]{134,(byte)(picture.Length>>16),(byte)(picture.Length>>8),(byte)picture.Length}).Concat(picture).ToArray();var lossless=Path.Combine(directory,"álbum.flac");File.WriteAllBytes(lossless,flac);
  check(AlbumArtReader.Embedded(lossless,CancellationToken.None)?.SequenceEqual(image)==true,"Extrai capa de bloco PICTURE FLAC");
  var broken=Path.Combine(directory,"inválido.mp3");File.WriteAllBytes(broken,new byte[]{73,68,51,3,0,0,127,127,127,127});check(AlbumArtReader.Embedded(broken,CancellationToken.None)==null,"Rejeita tamanho de capa inválido sem alocar memória excessiva");
  File.WriteAllBytes(Path.Combine(directory,"cover.jpg"),image);check(AlbumArtReader.Folder(broken)==Path.Combine(directory,"cover.jpg"),"Usa capa da pasta quando arquivo não contém imagem");
  File.WriteAllBytes(Path.Combine(directory,"inválido.png"),image);check(AlbumArtReader.Folder(broken)==Path.Combine(directory,"inválido.png"),"Prefere capa com mesmo nome da música");
  using var cancel=new CancellationTokenSource();cancel.Cancel();bool canceled=false;try{AlbumArtReader.Embedded(broken,cancel.Token);}catch(OperationCanceledException){canceled=true;}check(canceled,"Leitura de capa respeita cancelamento");
 }
}
