using System.Net;
using System.Text.RegularExpressions;
namespace RPMViewer.Services;
public sealed record InternetMedia(Uri Url,string? EmbedUrl,string Provider)
{
 public bool Embedded=>EmbedUrl!=null;
 public string DisplayName=>Embedded?"Vídeo · "+Provider:Uri.UnescapeDataString(System.IO.Path.GetFileName(Url.AbsolutePath)) is {Length:>0} name?name:"Transmissão · "+Url.Host;
 public static bool TryParse(string? input,out InternetMedia? result)
 {
  result=null;if(string.IsNullOrWhiteSpace(input)||input.Length>32768)return false;
  var value=input.Trim().Trim('\0','\uFEFF').Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
  if(!Uri.TryCreate(value,UriKind.Absolute,out var uri)||uri.Scheme is not "http" and not "https"||!string.IsNullOrEmpty(uri.UserInfo))return false;
  string host=uri.IdnHost.ToLowerInvariant(),path=uri.AbsolutePath.Trim('/'),id="";
  var query=uri.Query.TrimStart('?').Split('&',StringSplitOptions.RemoveEmptyEntries).Select(p=>p.Split('=',2)).Where(p=>p.Length==2).GroupBy(p=>p[0]).ToDictionary(g=>g.Key,g=>Uri.UnescapeDataString(g.First()[1]));
  if(host is "youtu.be" or "www.youtu.be")id=path.Split('/')[0];
  else if(host is "youtube.com" or "www.youtube.com" or "m.youtube.com" or "www.youtube-nocookie.com")
  {var parts=path.Split('/');id=path=="watch"&&query.TryGetValue("v",out var v)?v:parts.Length>=2&&parts[0] is "shorts" or "embed" or "live"?parts[1]:"";}
  if(id.Length>0)
  {
   if(!Regex.IsMatch(id,"^[a-zA-Z0-9_-]{11}$"))return false;
   result=new(uri,"https://www.youtube-nocookie.com/embed/"+id+"?autoplay=1&playsinline=1","YouTube");return true;
  }
  if(host is "vimeo.com" or "www.vimeo.com" or "player.vimeo.com")
  {var parts=path.Split('/');var video=host=="player.vimeo.com"&&parts.Length==2&&parts[0]=="video"?parts[1]:parts.Length==1?parts[0]:"";
   if(parts.Length==2&&parts[0]=="event"&&Regex.IsMatch(parts[1],"^[0-9]{1,15}$")){result=new(uri,null,"Vimeo · evento ao vivo");return true;}
   if(!Regex.IsMatch(video,"^[0-9]{1,15}$"))return false;result=new(uri,"https://player.vimeo.com/video/"+video+"?autoplay=1","Vimeo");return true;}
  if(host is "youtube.com" or "www.youtube.com" or "m.youtube.com" or "www.youtube-nocookie.com")
  {if(Regex.IsMatch(path,"^(@[a-zA-Z0-9_.-]+|channel/[a-zA-Z0-9_-]+|c/[a-zA-Z0-9_.-]+|user/[a-zA-Z0-9_.-]+)/live$")){result=new(uri,null,"YouTube · canal ao vivo");return true;}return false;}
  result=new(uri,null,"Link direto");return true;
 }
 public static bool TryHtml(string? html,out InternetMedia? result)
 {
  result=null;if(string.IsNullOrWhiteSpace(html)||html.Length>131072)return false;
  var match=Regex.Match(html,"<a\\b[^>]*\\bhref\\s*=\\s*[\"']([^\"']+)[\"']",RegexOptions.IgnoreCase,TimeSpan.FromMilliseconds(100));
  return match.Success&&TryParse(WebUtility.HtmlDecode(match.Groups[1].Value),out result);
 }
}
