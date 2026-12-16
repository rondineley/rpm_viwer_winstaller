using System.Windows;
namespace RPMViewer.Viewers;
public static class OfficeTheme
{
 public static ResourceDictionary Create()=>(ResourceDictionary)Application.LoadComponent(new Uri("/RPMViewer;component/Viewers/OfficeDark.xaml",UriKind.Relative));
}
