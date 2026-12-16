using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace RPMViewer.Services;
public sealed record DecodedImage(BitmapSource Bitmap,int Width,int Height,bool FullResolution);
public static class ImageMemoryCache
{
 sealed record Entry(DecodedImage Image,long Bytes);
 static readonly object gate=new();static readonly Dictionary<string,Entry> entries=new();static readonly LinkedList<string> order=new();
 static readonly SemaphoreSlim slots=new(2);const long Limit=128L*1024*1024;static long bytes;
 public static async Task<DecodedImage> GetAsync(string path,int edge,CancellationToken token)
 {
  var info=new FileInfo(path);string key=$"{info.FullName}|{info.Length}|{info.LastWriteTimeUtc.Ticks}|{edge}";
  lock(gate){if(entries.TryGetValue(key,out var found)){order.Remove(key);order.AddLast(key);return found.Image;}}
  await slots.WaitAsync(token);
  try
  {
   token.ThrowIfCancellationRequested();
   lock(gate){if(entries.TryGetValue(key,out var found))return found.Image;}
   var result=await Task.Run(()=>Decode(path,edge,token),token);token.ThrowIfCancellationRequested();
   long size=(long)result.Bitmap.PixelWidth*result.Bitmap.PixelHeight*Math.Max(4,(result.Bitmap.Format.BitsPerPixel+7)/8);
   if(size<=Limit)
   lock(gate)
   {
    if(!entries.ContainsKey(key))
    {
     while(order.Count>0&&(bytes+size>Limit||entries.Count>=8)){var first=order.First!.Value;bytes-=entries[first].Bytes;entries.Remove(first);order.RemoveFirst();}
     entries[key]=new(result,size);order.AddLast(key);bytes+=size;
    }
   }
   return result;
  }
  finally{slots.Release();}
 }
 static DecodedImage Decode(string path,int edge,CancellationToken token)
 {
  if(System.IO.Path.GetExtension(path).Equals(".webp",StringComparison.OrdinalIgnoreCase))
  {
   using var webp=new WebpDecoder(path,edge);var raster=webp.ReadFrame(0,token);
   var result=BitmapSource.Create(raster.PixelWidth,raster.PixelHeight,96,96,PixelFormats.Pbgra32,null,raster.Pixels,raster.PixelWidth*4);result.Freeze();
   return new(result,raster.Width,raster.Height,raster.PixelWidth==raster.Width&&raster.PixelHeight==raster.Height);
  }
  using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
  var decoder=BitmapDecoder.Create(stream,BitmapCreateOptions.DelayCreation,BitmapCacheOption.None);
  var frame=decoder.Frames[0];int width=frame.PixelWidth,height=frame.PixelHeight;ushort orientation=1;
  try
  {
   if(frame.Metadata is BitmapMetadata metadata)
    foreach(var query in new[]{"/app1/ifd/{ushort=274}","/ifd/{ushort=274}"})
     try{if(metadata.GetQuery(query) is ushort value){orientation=value;break;}}catch(NotSupportedException){}catch(ArgumentException){}
  }
  catch(Exception ex)when(ex is NotSupportedException or System.IO.IOException or ArgumentException){AppLog.Write("Metadados opcionais indisponíveis.",ex);}
  token.ThrowIfCancellationRequested();
  double ratio=edge<=0?1:Math.Min(1,(double)edge/Math.Max(width,height));
  stream.Position=0;var image=new BitmapImage();image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.CreateOptions=BitmapCreateOptions.PreservePixelFormat;image.StreamSource=stream;
  if(ratio<1)image.DecodePixelWidth=Math.Max(1,(int)Math.Round(width*ratio));
  image.EndInit();image.Freeze();BitmapSource bitmap=image;
  Transform? transform=orientation switch
  {2=>new ScaleTransform(-1,1),3=>new RotateTransform(180),4=>new ScaleTransform(1,-1),5=>new MatrixTransform(0,1,1,0,0,0),6=>new RotateTransform(90),7=>new MatrixTransform(0,-1,-1,0,0,0),8=>new RotateTransform(270),_=>null};
  if(transform!=null){bitmap=new TransformedBitmap(image,transform);bitmap.Freeze();}
  if(orientation is 5 or 6 or 7 or 8)(width,height)=(height,width);
  return new(bitmap,width,height,ratio>=1);
 }
 public static void Clear(){lock(gate){entries.Clear();order.Clear();bytes=0;}}
}
