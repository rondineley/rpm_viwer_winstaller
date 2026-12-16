namespace RPMViewer.Services;
public static class ContentSearch
{
 public static int Next(string text,string query,int start)
 {
  if(string.IsNullOrEmpty(query))return -1;
  int found=text.IndexOf(query,Math.Clamp(start,0,text.Length),StringComparison.OrdinalIgnoreCase);
  return found>=0?found:text.IndexOf(query,StringComparison.OrdinalIgnoreCase);
 }
}
