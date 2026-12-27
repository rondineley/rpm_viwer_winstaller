using System.Windows.Media;
namespace RPMViewer.Services;
public static class UiColors
{
 public const string Green="#1ED760";
 public static readonly SolidColorBrush GreenBrush=Create();
 static SolidColorBrush Create(){var brush=new SolidColorBrush(Color.FromRgb(30,215,96));brush.Freeze();return brush;}
}
