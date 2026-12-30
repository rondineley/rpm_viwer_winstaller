using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
namespace RPMViewer.Services;
/// <summary>Per-pixel WPF alpha, enabled when the main HWND is created. No Accent,
/// DWM glass, uniform window opacity or late mutation of native layering styles.</summary>
internal static class DimmedBackdrop
{
 sealed class State {public bool Enabled;}
 static readonly ConditionalWeakTable<Window,State> states=new();
 public static bool IsActive(Window window)=>states.TryGetValue(window,out var state)&&state.Enabled;
 public static string Describe(Window window)=>IsActive(window)?"Fundo transparente escurecido, sem desfoque. Composição por pixel do WPF; mídia em camada separada.":"Fundo sólido: efeito desativado, conteúdo sem transparência ou modo de recuperação/alto contraste.";
 public static bool Apply(Window window,bool enabled,double percent=60)
 {
  if(!enabled||!window.AllowsTransparency){states.GetValue(window,_=>new State()).Enabled=false;window.Background=Brushes.Black;return false;}
  states.GetValue(window,_=>new State()).Enabled=true;
  var brush=new SolidColorBrush(Color.FromArgb(MediaStageLayout.DimAlpha(percent),26,32,28));brush.Freeze();
  window.Background=brush;return true;
 }
}
