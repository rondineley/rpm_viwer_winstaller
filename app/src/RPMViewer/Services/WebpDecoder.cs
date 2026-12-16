using System.IO;
using System.Runtime.InteropServices;
using SkiaSharp;
namespace RPMViewer.Services;
public sealed record WebpFrame(byte[] Pixels,int PixelWidth,int PixelHeight,int Width,int Height,int Duration);
public sealed class WebpDecoder : IDisposable
{
 readonly SKCodec codec;
 readonly SKBitmap bitmap;
 readonly SKManagedStream stream;
 readonly SKCodecFrameInfo[] frames;
 public int Width {get;}
 public int Height {get;}
 public int FrameCount {get;}
 public int Repetitions=>codec.RepetitionCount;
 int previous=-1;
 public WebpDecoder(string path,int edge=2048)
 {
  var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
  if(file.Length>256L*1024*1024){file.Dispose();throw new IOException("O WebP ultrapassa o limite de leitura de 256 MB.");}
  stream=new SKManagedStream(file,true);
  try
  {
   codec=SKCodec.Create(stream)??throw new InvalidDataException("O conteúdo não é uma imagem WebP válida.");
   if(codec.EncodedFormat!=SKEncodedImageFormat.Webp)throw new InvalidDataException("O conteúdo deste arquivo não corresponde ao formato WebP.");
   Width=codec.Info.Width;Height=codec.Info.Height;
   if(Width<=0||Height<=0||(long)Width*Height>100_000_000)throw new InvalidDataException("Dimensões WebP inválidas ou excessivas (limite: 100 megapixels).");
   var ratio=edge<=0?1:Math.Min(1,(float)edge/Math.Max(Width,Height));
   var size=codec.GetScaledDimensions(ratio);
   if((long)size.Width*size.Height>32_000_000)throw new InvalidDataException("A imagem decodificada ultrapassa o limite de memória.");
   bitmap=new SKBitmap(new SKImageInfo(size.Width,size.Height,SKColorType.Bgra8888,SKAlphaType.Premul));
   FrameCount=Math.Max(1,codec.FrameCount);if(FrameCount>10000)throw new InvalidDataException("A animação ultrapassa o limite de 10.000 quadros.");frames=codec.FrameInfo;
  }
  catch{bitmap?.Dispose();codec?.Dispose();stream.Dispose();throw;}
 }
 public WebpFrame ReadFrame(int index,CancellationToken token=default)
 {
  token.ThrowIfCancellationRequested();if(index<0||index>=FrameCount)throw new ArgumentOutOfRangeException(nameof(index));
  if(index==0){bitmap.Erase(SKColors.Transparent);previous=-1;}
  var result=codec.GetPixels(bitmap.Info,bitmap.GetPixels(),new SKCodecOptions(index,previous));
  if(result!=SKCodecResult.Success)throw new InvalidDataException("Não foi possível decodificar o WebP: "+result);
  previous=index;token.ThrowIfCancellationRequested();
  var pixels=new byte[checked(bitmap.RowBytes*bitmap.Height)];Marshal.Copy(bitmap.GetPixels(),pixels,0,pixels.Length);
  int duration=index<frames.Length?Math.Clamp(frames[index].Duration,20,60000):100;
  return new(pixels,bitmap.Width,bitmap.Height,Width,Height,duration);
 }
 public void Dispose(){bitmap.Dispose();codec.Dispose();stream.Dispose();}
}
