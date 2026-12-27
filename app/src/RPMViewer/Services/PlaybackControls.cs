namespace RPMViewer.Services;
/// <summary>Playback controls independent of WPF/native playback.</summary>
public static class PlaybackControls
{
 // VLC 3.0.21 equalizer.c applies EQZ_IN_FACTOR=0.25 even with flat bands.
 // Compensate that attenuation before applying the requested gain (single pass).
 public const double EqualizerInputFactor=.25;
 public static double Volume(double value)=>double.IsFinite(value)?Math.Round(Math.Clamp(value,0,200),1):0;
 public static double Brightness(double value)=>double.IsFinite(value)?Math.Round(Math.Clamp(value,0,200),1):100;
 public static double StartVolume(double saved,double lastAudible)=>Volume(saved)>0?Volume(saved):Volume(lastAudible)>0?Volume(lastAudible):50;
 public static int RepeatCount(bool loop,bool network)=>loop&&!network?65535:0;
 public static (int NativeVolume,float Preamp) AudioGain(double percent)
 {
  percent=Volume(percent);if(percent==0)return (0,0);
  int native=(int)Math.Ceiling(Math.Min(percent,100));
  return (native,(float)Math.Clamp(20*Math.Log10(percent/native/EqualizerInputFactor),-20,20));
 }
 public static int WheelDelta(uint data)=>unchecked((short)(data>>16));
 public static bool WheelInside(int x,int y,int left,int top,int right,int bottom)=>x>=left&&x<right&&y>=top&&y<bottom;
 public static double LegacyVolume(double slider)=>Math.Round(Math.Pow(Math.Clamp(slider,0,100)/100,2)*100);
}
