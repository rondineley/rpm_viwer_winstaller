namespace RPMViewer.Services;
public static class OnlinePlayback
{
 static readonly HashSet<string> DirectExtensions=new(StringComparer.OrdinalIgnoreCase){".m3u8",".mpd",".m3u",".mp4",".webm",".mkv",".mov",".avi",".ts",".aac",".mp3",".ogg",".opus",".flac",".wav",".m4a"};
 public static bool IsDirect(Uri url)=>DirectExtensions.Contains(System.IO.Path.GetExtension(url.AbsolutePath));
 static readonly string[] AdvertisingHosts={"doubleclick.net","googlesyndication.com","googleadservices.com","adnxs.com","adsrvr.org","advertising.com","ads-twitter.com"};
 public static bool IsAdvertising(Uri url)=>AdvertisingHosts.Any(host=>url.IdnHost.Equals(host,StringComparison.OrdinalIgnoreCase)||url.IdnHost.EndsWith("."+host,StringComparison.OrdinalIgnoreCase));
}
