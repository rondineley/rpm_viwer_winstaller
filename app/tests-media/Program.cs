using System.Security.Cryptography;
using RPMViewer.Services;
int count=0;
void Check(bool value,string name){if(!value)throw new Exception(name);count++;Console.WriteLine("OK: "+name);}
var image=Path.Combine(AppContext.BaseDirectory,"fixtures","transparência.webp");var original=SHA256.HashData(File.ReadAllBytes(image));
using(var webp=new WebpDecoder(image))
{
 var frame=webp.ReadFrame(0);Check(frame.Width==4&&frame.Height==2,"Decodifica WebP real com nome acentuado sem WIC/WebView2");
 Check(frame.Pixels[3]==255&&frame.Pixels[2]>240,"Pixel opaco tem cor e alfa corretos em BGRA");
 Check(frame.Pixels[3*4+3]==0,"Preserva transparência WebP");Check(frame.Pixels.Length==4*2*4,"Raster tem tamanho esperado");
}
Check(SHA256.HashData(File.ReadAllBytes(image)).SequenceEqual(original),"Decodificar preserva o arquivo original");
using(var animation=new WebpDecoder(Path.Combine(AppContext.BaseDirectory,"fixtures","animado.webp")))
{
 Check(animation.FrameCount==2,"Reconhece quadros reais de WebP animado");var first=animation.ReadFrame(0);var next=animation.ReadFrame(1);
 Check(!first.Pixels.SequenceEqual(next.Pixels),"Decodifica conteúdo diferente no segundo quadro");Check(first.Duration>=20&&next.Duration>=20,"Respeita duração dos quadros");
 Check(animation.ReadFrame(0).Pixels.SequenceEqual(first.Pixels),"Reinício da animação não reaproveita pixels antigos");
}
var root=Path.Combine(Path.GetTempPath(),"rpm-media-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
try
{
 var corrupt=Path.Combine(root,"inválido.webp");File.WriteAllText(corrupt,"isto não é WebP");bool rejected=false;try{using var d=new WebpDecoder(corrupt);}catch(InvalidDataException){rejected=true;}Check(rejected,"WebP inválido gera erro claro");
 var large=Path.Combine(root,"grande.webp");using(var f=File.Create(large))f.SetLength(256L*1024*1024+1);rejected=false;try{using var d=new WebpDecoder(large);}catch(IOException){rejected=true;}Check(rejected,"Limite de arquivo impede leitura excessiva");
 using var cancel=new CancellationTokenSource();cancel.Cancel();using var codec=new WebpDecoder(image);rejected=false;try{codec.ReadFrame(0,cancel.Token);}catch(OperationCanceledException){rejected=true;}Check(rejected,"Decodificação respeita cancelamento");
}
finally{Directory.Delete(root,true);}
Check(InternetMedia.TryParse("https://cdn.example/video.mp4?token=abc",out var direct)&&direct is {Embedded:false}&&direct.Url.Query=="?token=abc","Preserva URL de mídia com assinatura/query");
Check(direct!.DisplayName=="video.mp4"&&!direct.DisplayName.Contains("abc"),"Título não revela tokens do link");
Check(InternetMedia.TryParse("https://youtu.be/aqz-KE-bpKQ?t=10",out var youtube)&&youtube!.EmbedUrl=="https://www.youtube-nocookie.com/embed/aqz-KE-bpKQ?autoplay=1&playsinline=1","Link curto vira player público do YouTube");
Check(InternetMedia.TryParse("https://www.youtube.com/watch?v=aqz-KE-bpKQ&list=abc",out youtube)&&youtube!.Provider=="YouTube","Reconhece link normal do YouTube");
Check(InternetMedia.TryParse("https://www.youtube.com/shorts/aqz-KE-bpKQ",out youtube)&&youtube!.Embedded,"Reconhece Shorts");
Check(InternetMedia.TryParse("https://vimeo.com/1234567",out var vimeo)&&vimeo!.EmbedUrl!.Contains("player.vimeo.com/video/1234567"),"Vimeo usa player oficial incorporado");
Check(InternetMedia.TryParse("https://cdn.example/live.m3u8\nTítulo do vídeo",out direct)&&!direct!.Embedded,"Formato de arraste com URL e título");
Check(InternetMedia.TryHtml("<a href=\"https://cdn.example/v.mp4?x=1&amp;y=2\">Vídeo</a>",out direct)&&direct!.Url.Query=="?x=1&y=2","Extrai link HTML de navegador e decodifica entidades");
Check(InternetMedia.TryParse("https://www.youtube.com/@canal/live",out var channel)&&!channel!.Embedded,"Canal YouTube ao vivo abre como página da plataforma");
Check(InternetMedia.TryParse("https://vimeo.com/event/123456",out var liveEvent)&&!liveEvent!.Embedded,"Evento Vimeo abre como página de live");
foreach(var invalid in new[]{"javascript:alert(1)","file:///C:/teste.mp4","ftp://example.com/v.mp4","https://user:senha@example.com/v.mp4","https://youtube.com/playlist?list=abc","texto comum","https://youtu.be/invalid"})
 Check(!InternetMedia.TryParse(invalid,out _),"Rejeita esquema, credenciais ou conteúdo inválido: "+invalid.Split(':')[0]);
Check(!InternetMedia.TryParse(new string('a',40000),out _),"Limite do texto arrastado");
Console.WriteLine(count+" verificações de mídia passaram.");
