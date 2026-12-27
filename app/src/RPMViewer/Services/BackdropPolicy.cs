namespace RPMViewer.Services;

public static class BackdropPolicy
{
 public static double TransparencyToDim(double percent)=>1-Math.Clamp(double.IsFinite(percent)?percent:90,0,100)/100;
 public static double TintOpacity(bool systemAcrylic,double preferred)=>Math.Clamp(double.IsFinite(preferred)?preferred:.64,0,1)*(systemAcrylic ? .35 : 1);
 public enum Engine { None, DwmAcrylic, LegacyAccent }
 public static Engine Select(int build,Func<bool> dwmAcrylic,Func<bool> legacyAccent)
 {
  // A successful compatibility call is not evidence of visible blur on Windows 11.
  if(build>=22621&&dwmAcrylic())return Engine.DwmAcrylic;
  if(build>=17763&&legacyAccent())return Engine.LegacyAccent;
  return Engine.None;
 }
}
