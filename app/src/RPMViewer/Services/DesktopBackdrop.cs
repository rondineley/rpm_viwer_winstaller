using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;
using Microsoft.Win32;
namespace RPMViewer.Services;

/// <summary>Native blur with a solid fallback. Accent-policy values are a compatibility
/// interface, not a guaranteed Windows contract; documented DWM Acrylic is the fallback.</summary>
public static class DesktopBackdrop
{
 [StructLayout(LayoutKind.Sequential)] struct Margins {public int Left,Right,Top,Bottom;public Margins(int value){Left=Right=Top=Bottom=value;}}
 [StructLayout(LayoutKind.Sequential)] struct Accent {public int State,Flags;public uint Color;public int Animation;}
 [StructLayout(LayoutKind.Sequential)] struct CompositionData {public int Attribute;public nint Data;public nuint Size;}
 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(nint window,int attribute,ref int value,int size);
 [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(nint window,ref Margins margins);
 [DllImport("dwmapi.dll")] static extern int DwmIsCompositionEnabled([MarshalAs(UnmanagedType.Bool)] out bool enabled);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SetWindowCompositionAttribute(nint window,ref CompositionData data);
 static readonly Dictionary<nint,string> active=new();
 public static void ApplyCorners(Window window)
 {
  if(!OperatingSystem.IsWindowsVersionAtLeast(10,0,22000))return;
  var handle=new WindowInteropHelper(window).Handle;if(handle==0)return;
  int corner=window.WindowState==WindowState.Normal?2:1;DwmSetWindowAttribute(handle,33,ref corner,sizeof(int));
 }
 public static string Status {get;private set;}="Fundo sólido.";
 static bool SetAccent(nint handle,bool enabled)
 {
  nint memory=Marshal.AllocHGlobal(Marshal.SizeOf<Accent>());
  try
  {
   // Windows 11 22H2 removed classic state 3. State 4 uses a low-alpha ABGR tint.
   var accent=new Accent{State=enabled?(OperatingSystem.IsWindowsVersionAtLeast(10,0,22621)?4:3):0,Flags=enabled?4:0,Color=enabled?0x30080808u:0};
   Marshal.StructureToPtr(accent,memory,false);
   var data=new CompositionData{Attribute=19,Data=memory,Size=(nuint)Marshal.SizeOf<Accent>()};
   return SetWindowCompositionAttribute(handle,ref data);
  }
  catch(EntryPointNotFoundException){return false;}
  finally{Marshal.FreeHGlobal(memory);}
 }
 static void Reset(Window window,nint handle)
 {
  if(!active.Remove(handle))return;
  try
  {
   SetAccent(handle,false);int none=1;DwmSetWindowAttribute(handle,38,ref none,sizeof(int));
   var margins=new Margins(0);DwmExtendFrameIntoClientArea(handle,ref margins);
   var chrome=WindowChrome.GetWindowChrome(window);if(chrome!=null)chrome.GlassFrameThickness=new Thickness(0);
   var source=HwndSource.FromHwnd(handle);if(source?.CompositionTarget!=null)source.CompositionTarget.BackgroundColor=Colors.Black;
  }
  catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("Não foi possível restaurar fundo sólido.",ex);}
 }
 public static bool Apply(Window window,bool enabled,bool refresh=false)
 {
  var handle=new WindowInteropHelper(window).Handle;if(handle==0){Status="Aguardando a janela.";return false;}
  if(!enabled){Reset(window,handle);Status="Fundo sólido: opção desativada ou conteúdo sem efeito de vidro.";return false;}
  if(!OperatingSystem.IsWindowsVersionAtLeast(10,0,17763)){Reset(window,handle);Status="Fundo sólido: esta versão do Windows não é compatível.";return false;}
  try
  {
   var raw=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","EnableTransparency",1);
   if(SystemParameters.HighContrast||raw is int preference&&preference==0)
   {Reset(window,handle);Status=SystemParameters.HighContrast?"Fundo sólido: alto contraste ativado.":"Fundo sólido: efeitos de transparência desativados nas configurações do Windows.";return false;}
   if(DwmIsCompositionEnabled(out bool composition)!=0||!composition){Reset(window,handle);Status="Fundo sólido: composição do Windows indisponível.";return false;}
   if(!refresh&&active.TryGetValue(handle,out var current)){Status=current;return true;}
   // Register the attempt before native changes, so partial failure is also rolled back.
   active[handle]="Preparando desfoque.";
   int none=1;DwmSetWindowAttribute(handle,38,ref none,sizeof(int));
   int dark=1;DwmSetWindowAttribute(handle,20,ref dark,sizeof(int));
   var chrome=WindowChrome.GetWindowChrome(window);if(chrome!=null)chrome.GlassFrameThickness=new Thickness(-1);
   var source=HwndSource.FromHwnd(handle);if(source?.CompositionTarget!=null)source.CompositionTarget.BackgroundColor=Colors.Transparent;
   var margins=new Margins(-1);if(DwmExtendFrameIntoClientArea(handle,ref margins)!=0){Reset(window,handle);Status="Fundo sólido: não foi possível preparar a superfície transparente.";return false;}
   string mode;
   if(SetAccent(handle,true))mode="Desfoque nativo solicitado: composição de vidro com baixa opacidade.";
   else
   {
    int material=3;
    if(!OperatingSystem.IsWindowsVersionAtLeast(10,0,22621)||DwmSetWindowAttribute(handle,38,ref material,sizeof(int))!=0)
    {Reset(window,handle);Status="Fundo sólido: o Windows recusou os mecanismos de desfoque.";return false;}
    mode="Desfoque nativo solicitado: Desktop Acrylic (alternativa do Windows).";
   }
   active[handle]=Status=mode;return true;
  }
  catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("Efeito indisponível; usando fundo sólido.",ex);Reset(window,handle);Status="Fundo sólido: falha ao configurar a composição. Consulte o registro do aplicativo.";return false;}
 }
}
