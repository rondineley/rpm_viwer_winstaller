using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using LibVLCSharp.Shared;
using Windows.Storage;
using Windows.Storage.Streams;
using MediaPlayer=LibVLCSharp.Shared.MediaPlayer;
using NativePdf=Windows.Data.Pdf.PdfDocument;
namespace RPMViewer.Services;

// Private, windowless Shell worker. No viewer startup, preferences writes, original edits or document uploads.
public static class ThumbnailWorker
{
 [DllImport("shell32.dll")] static extern int SHGetKnownFolderPath(ref Guid id,uint flags,IntPtr token,out IntPtr path);
 internal static string WorkRoot(){var id=new Guid("A520A1A4-1780-4FF6-BD18-167343C5AF16");Marshal.ThrowExceptionForHR(SHGetKnownFolderPath(ref id,0,IntPtr.Zero,out var pointer));try{return Path.Combine(Marshal.PtrToStringUni(pointer)!,"RPMViewer","ThumbnailWork");}finally{Marshal.FreeCoTaskMem(pointer);}}
 public static int Run(string[] args)
 {
  if(args.Length!=4||!int.TryParse(args[3],out var edge)||edge<1||edge>512)return 2;
  int result=1;var dispatcher=Dispatcher.CurrentDispatcher;SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(dispatcher));
  dispatcher.BeginInvoke(new Action(async()=>
  {
   try
   {
    string source=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]),work=Path.GetDirectoryName(output)!;
    string low=WorkRoot();
    if(!string.Equals(Path.GetDirectoryName(work),low,StringComparison.OrdinalIgnoreCase)||!Guid.TryParse(Path.GetFileName(work),out _)||Path.GetFileName(output)!="thumbnail.png"||source.Equals(output,StringComparison.OrdinalIgnoreCase)||source.StartsWith("\\\\",StringComparison.Ordinal)||!File.Exists(source))return;
    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(14));
    var bitmap=await RenderAsync(source,work,edge,timeout.Token);timeout.Token.ThrowIfCancellationRequested();
    var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using(var file=new FileStream(output,FileMode.CreateNew,FileAccess.Write,FileShare.Read))encoder.Save(file);result=0;
   }
   catch(Exception){result=1;} // Return a normal icon on failure, never an Explorer-triggered dialog.
   finally{dispatcher.BeginInvokeShutdown(DispatcherPriority.Background);}
  }));Dispatcher.Run();return result;
 }
 static async Task<BitmapSource> RenderAsync(string source,string work,int edge,CancellationToken token)
 {
  string kind=FileKinds.Kind(source);
  if(kind=="Imagens")return Image(source,edge);
  if(kind=="PDFs")return await PdfAsync(source,edge,token);
  if(kind=="Vídeos")return await VideoAsync(source,edge,token);
  if(kind=="Áudios")
  {
   var cover=AlbumArtReader.Embedded(source,token);if(cover!=null){using var bytes=new MemoryStream(cover);return Image(bytes,edge);}
   var folder=AlbumArtReader.Folder(source);return folder!=null?Image(folder,edge):await WaveformAsync(source,edge,token);
  }
  if(kind=="Código e texto"||Path.GetExtension(source).Equals(".csv",StringComparison.OrdinalIgnoreCase))return Text(source,edge);
  if(OfficeFormats.IsOffice(source))
  {
   if(new FileInfo(source).Length>256L*1024*1024)throw new InvalidDataException("Documento excessivo para miniatura.");
   var preview=EmbeddedOfficePreview(source,edge);if(preview!=null)return preview;
   if(OfficeFormats.Family(source)=="Calc")return Spreadsheet(source,edge);
   if(LocalOfficeDocument.Supports(source))
   {
    var doc=LocalOfficeDocument.Open(source,token);string text=string.Join("\n",doc.Pages.FirstOrDefault()?.Paragraphs.Take(30).Select(p=>p.Text)??Array.Empty<string>());
    return Page(edge,c=>{c.DrawRectangle(Brushes.White,null,new Rect(0,0,640,820));DrawText(c,Path.GetFileName(source),new Point(38,25),18,Brushes.SlateGray,564,26);DrawText(c,text,new Point(38,70),16,Brushes.Black,564,710);});
   }
   throw new InvalidDataException("Sem prévia incorporada para este formato.");
  }
  throw new InvalidDataException("Formato sem miniatura.");
 }
 static bool IsWebp(string path){using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);Span<byte> header=stackalloc byte[12];return file.Read(header)==12&&header[..4].SequenceEqual("RIFF"u8)&&header[8..].SequenceEqual("WEBP"u8);}
 static BitmapSource Image(string path,int edge)
 {
  if(IsWebp(path))
  {using var decoder=new WebpDecoder(path,edge);var frame=decoder.ReadFrame(0);var image=BitmapSource.Create(frame.PixelWidth,frame.PixelHeight,96,96,PixelFormats.Pbgra32,null,frame.Pixels,frame.PixelWidth*4);image.Freeze();return Fit(image,edge);}
  using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);return Image(file,edge);
 }
 static BitmapSource Image(Stream input,int edge)
 {
  var decoder=BitmapDecoder.Create(input,BitmapCreateOptions.DelayCreation,BitmapCacheOption.None);var frame=decoder.Frames[0];
  if(frame.PixelWidth<=0||frame.PixelHeight<=0||(long)frame.PixelWidth*frame.PixelHeight>100_000_000)throw new InvalidDataException("Imagem excessiva.");
  ushort orientation=1;
  try{if(frame.Metadata is BitmapMetadata metadata)foreach(var query in new[]{"/app1/ifd/{ushort=274}","/ifd/{ushort=274}"})try{if(metadata.GetQuery(query) is ushort value){orientation=value;break;}}catch(NotSupportedException){}catch(ArgumentException){}}
  catch(Exception ex)when(ex is NotSupportedException or IOException or ArgumentException){}
  var preview=Fit(frame,edge);Transform? transform=orientation switch{2=>new ScaleTransform(-1,1),3=>new RotateTransform(180),4=>new ScaleTransform(1,-1),5=>new MatrixTransform(0,1,1,0,0,0),6=>new RotateTransform(90),7=>new MatrixTransform(0,-1,-1,0,0,0),8=>new RotateTransform(270),_=>null};
  if(transform==null)return preview;var corrected=new TransformedBitmap(preview,transform);corrected.Freeze();return corrected;
 }
 static BitmapSource Fit(BitmapSource source,int edge)
 {
  var ratio=Math.Min(1,(double)edge/Math.Max(source.PixelWidth,source.PixelHeight));int w=Math.Max(1,(int)(source.PixelWidth*ratio)),h=Math.Max(1,(int)(source.PixelHeight*ratio));
  var visual=new DrawingVisual();using(var drawing=visual.RenderOpen())drawing.DrawImage(source,new Rect(0,0,w,h));var target=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);target.Render(visual);target.Freeze();return target;
 }
 static BitmapSource? EmbeddedOfficePreview(string source,int edge)
 {
  try
  {
   using var file=File.OpenRead(source);Span<byte> header=stackalloc byte[2];if(file.Read(header)!=2||header[0]!='P'||header[1]!='K')return null;file.Position=0;using var zip=new ZipArchive(file,ZipArchiveMode.Read);
   foreach(var name in new[]{"docProps/thumbnail.jpeg","docProps/thumbnail.jpg","docProps/thumbnail.png","Thumbnails/thumbnail.png"})
   {var entry=zip.GetEntry(name);if(entry==null||entry.Length>8*1024*1024)continue;using var input=entry.Open();using var bytes=new MemoryStream();input.CopyTo(bytes);bytes.Position=0;return Image(bytes,edge);}
  }catch(Exception ex)when(ex is IOException or NotSupportedException or ArgumentException){}return null;
 }
 static async Task<BitmapSource> PdfAsync(string path,int edge,CancellationToken token)
 {
  var file=await StorageFile.GetFileFromPathAsync(path).AsTask(token);var pdf=await NativePdf.LoadFromFileAsync(file).AsTask(token);if(pdf.PageCount==0)throw new InvalidDataException();using var page=pdf.GetPage(0);
  var ratio=edge/Math.Max(page.Size.Width,page.Size.Height);using var stream=new InMemoryRandomAccessStream();
  await page.RenderToStreamAsync(stream,new Windows.Data.Pdf.PdfPageRenderOptions{DestinationWidth=(uint)Math.Max(1,page.Size.Width*ratio),DestinationHeight=(uint)Math.Max(1,page.Size.Height*ratio)}).AsTask(token);
  stream.Seek(0);using var input=stream.AsStreamForRead();return Image(input,edge);
 }
 static BitmapSource Text(string path,int edge)
 {
  string content=ThumbnailText.Read(path);
  return Page(edge,context=>{context.DrawRectangle(Brushes.White,null,new Rect(0,0,640,820));DrawText(context,Path.GetFileName(path),new Point(38,25),18,Brushes.SlateGray,564,26);DrawText(context,content,new Point(38,70),15,Brushes.Black,564,710,"Consolas");});
 }
 static void DrawText(DrawingContext context,string text,Point point,double size,Brush brush,double width,double height,string font="Segoe UI")
 {var formatted=new FormattedText(text,CultureInfo.GetCultureInfo("pt-BR"),FlowDirection.LeftToRight,new Typeface(font),size,brush,1){MaxTextWidth=width,MaxTextHeight=height,Trimming=TextTrimming.CharacterEllipsis};context.DrawText(formatted,point);}
 static BitmapSource Page(int edge,Action<DrawingContext> draw,int width=640,int height=820)
 {
  var visual=new DrawingVisual();using(var context=visual.RenderOpen()){context.PushTransform(new ScaleTransform((double)edge/Math.Max(width,height),(double)edge/Math.Max(width,height)));draw(context);context.Pop();}
  var target=new RenderTargetBitmap(Math.Max(1,edge*width/Math.Max(width,height)),Math.Max(1,edge*height/Math.Max(width,height)),96,96,PixelFormats.Pbgra32);target.Render(visual);target.Freeze();return target;
 }
 static BitmapSource Spreadsheet(string path,int edge)
 {
  using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);using var reader=ExcelDataReader.ExcelReaderFactory.CreateReader(file);
  var rows=new List<string[]>();while(rows.Count<18&&reader.Read())rows.Add(Enumerable.Range(0,Math.Min(6,reader.FieldCount)).Select(i=>Convert.ToString(reader.GetValue(i),CultureInfo.GetCultureInfo("pt-BR"))??"").ToArray());
  return Page(edge,context=>
  {
   context.DrawRectangle(Brushes.White,null,new Rect(0,0,640,820));DrawText(context,reader.Name??"Planilha",new Point(28,22),18,Brushes.DarkGreen,580,35);
   var pen=new Pen(Brushes.LightGray,1);for(int r=0;r<rows.Count;r++)for(int c=0;c<rows[r].Length;c++){context.DrawRectangle(null,pen,new Rect(28+c*96,70+r*36,96,36));DrawText(context,rows[r][c],new Point(32+c*96,76+r*36),13,Brushes.Black,87,24);}
  });
 }
 static LibVLC Engine(){Core.Initialize(Path.Combine(AppContext.BaseDirectory,"libvlc","win-x64"));return new LibVLC("--ignore-config","--no-lua","--no-metadata-network-access","--avcodec-hw=none","--quiet");}
 static async Task<BitmapSource> VideoAsync(string source,int edge,CancellationToken token)
 {
  using var engine=Engine();using var media=new Media(engine,source,FromType.FromPath);await media.Parse(MediaParseOptions.ParseLocal,2500,token);
  var track=media.Tracks.FirstOrDefault(t=>t.TrackType==TrackType.Video).Data.Video;uint width=track.Width,height=track.Height;if((int)track.Orientation>=4)(width,height)=(height,width);if(width==0||height==0||width>32768||height>32768)throw new InvalidDataException("Sem faixa de vídeo.");
  double ratio=(double)edge/Math.Max(width,height);width=(uint)Math.Max(1,width*ratio);height=(uint)Math.Max(1,height*ratio);uint stride=(width*4+31)/32*32;
  IntPtr pixels=Marshal.AllocHGlobal(checked((int)(stride*height)));var completed=new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
  try
  {
   using var player=new MediaPlayer(engine);player.SetVideoFormat("RV32",width,height,stride);
   player.SetVideoCallbacks((_,planes)=>{Marshal.WriteIntPtr(planes,pixels);return IntPtr.Zero;},(_,_,_)=>{if(completed.Task.IsCompleted)return;try{var bytes=new byte[stride*height];Marshal.Copy(pixels,bytes,0,bytes.Length);completed.TrySetResult(bytes);}catch(Exception ex){completed.TrySetException(ex);}},(_,_)=>{});
   media.AddOption(":no-audio");if(media.Duration>2000)media.AddOption(":start-time=1");player.Media=media;player.EncounteredError+=(_,_)=>completed.TrySetException(new InvalidDataException("Vídeo inválido."));
   if(!player.Play())throw new InvalidDataException();byte[] frame;try{frame=await completed.Task.WaitAsync(token);}finally{player.Stop();}
   var bitmap=BitmapSource.Create((int)width,(int)height,96,96,PixelFormats.Bgr32,null,frame,(int)stride);bitmap.Freeze();return bitmap;
  }finally{Marshal.FreeHGlobal(pixels);}
 }
 static async Task<BitmapSource> WaveformAsync(string source,int edge,CancellationToken token)
 {
  using var engine=Engine();using var media=new Media(engine,source,FromType.FromPath);using var player=new MediaPlayer(engine);var samples=new List<short>(132300);var completed=new TaskCompletionSource<short[]>(TaskCreationOptions.RunContinuationsAsynchronously);
  player.SetAudioFormat("S16N",44100,1);player.SetAudioCallbacks((_,pointer,count,_)=>{if(completed.Task.IsCompleted)return;try{lock(samples){int n=(int)Math.Min(count,132300-samples.Count);var chunk=new short[n];Marshal.Copy(pointer,chunk,0,n);samples.AddRange(chunk);if(samples.Count>=132300)completed.TrySetResult(samples.ToArray());}}catch(Exception ex){completed.TrySetException(ex);}},null,null,null,_=>{lock(samples)if(samples.Count>0)completed.TrySetResult(samples.ToArray());});
  player.EndReached+=(_,_)=>{lock(samples)if(samples.Count>0)completed.TrySetResult(samples.ToArray());else completed.TrySetException(new InvalidDataException());};player.EncounteredError+=(_,_)=>completed.TrySetException(new InvalidDataException());media.AddOption(":no-video");player.Media=media;if(!player.Play())throw new InvalidDataException();short[] data;try{data=await completed.Task.WaitAsync(token);}finally{player.Stop();}
  return Page(edge,context=>{context.DrawRectangle(new SolidColorBrush(Color.FromRgb(14,14,20)),null,new Rect(0,0,640,640));DrawText(context,"ÁUDIO · INÍCIO",new Point(38,30),20,Brushes.LightGray,564,40);for(int i=0;i<80;i++){int a=i*data.Length/80,b=Math.Max(a+1,(i+1)*data.Length/80);double peak=0;for(int j=a;j<b&&j<data.Length;j++)peak=Math.Max(peak,Math.Abs((double)data[j])/32768);double h=Math.Max(2,peak*330);context.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(156,145,255)),null,new Rect(40+i*7,320-h/2,4,h),2,2);}},640,640);
 }
}
