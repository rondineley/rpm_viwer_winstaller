namespace RPMViewer.Services;

public static class BackdropPolicy
{
 public static double TransparencyToDim(double percent)=>1-Math.Clamp(double.IsFinite(percent)?percent:98,0,100)/100;
 public static double TintOpacity(bool systemAcrylic,double preferred)=>Math.Clamp(double.IsFinite(preferred)?preferred:.64,0,1)*(systemAcrylic ? .35 : 1);
 public enum Engine { None, DwmAcrylic, LegacyAccent, Clear }
 public static Engine Select(int build,bool clear,Func<bool> transparent,Func<bool> dwmAcrylic,Func<bool> legacyAccent)
 {
  if(clear&&build>=17763&&transparent())return Engine.Clear;
  return Select(build,dwmAcrylic,legacyAccent);
 }
 public static Engine Select(int build,Func<bool> dwmAcrylic,Func<bool> legacyAccent)
 {
  // A successful compatibility call is not evidence of visible blur on Windows 11.
  if(build>=22621&&dwmAcrylic())return Engine.DwmAcrylic;
  if(build>=17763&&legacyAccent())return Engine.LegacyAccent;
  return Engine.None;
 }
}
