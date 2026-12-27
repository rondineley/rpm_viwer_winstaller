using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;
using Microsoft.Win32;
namespace RPMViewer.Services;

/// <summary>Native blur with a solid fallback. Accent-policy values are a compatibility
/// interface, not a guaranteed Windows contract. Windows 11 prefers documented DWM Acrylic.</summary>
public static class DesktopBackdrop
{
 [StructLayout(LayoutKind.Sequential)] struct Margins {public int Left,Right,Top,Bottom;public Margins(int value){Left=Right=Top=Bottom=value;}}
 [StructLayout(LayoutKind.Sequential)] struct Accent {public int State,Flags;public uint Color;public int Animation;}
 [StructLayout(LayoutKind.Sequential)] struct CompositionData {public int Attribute;public nint Data;public nuint Size;}
 [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(nint window,int attribute,out int value,int size);
 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(nint window,int attribute,ref int value,int size);
 [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(nint window,ref Margins margins);
 [DllImport("dwmapi.dll")] static extern int DwmIsCompositionEnabled([MarshalAs(UnmanagedType.Bool)] out bool enabled);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SetWindowCompositionAttribute(nint window,ref CompositionData data);
 static readonly Dictionary<nint,string> active=new();
 static readonly Dictionary<nint,string> reports=new();
 static readonly HashSet<nint> systemAcrylic=new();
 public static bool UsesSystemAcrylic(Window window)=>systemAcrylic.Contains(new WindowInteropHelper(window).Handle);
 public static string Describe(Window window)=>reports.TryGetValue(new WindowInteropHelper(window).Handle,out var report)?report:Status;
 static bool Report(nint handle,string report,bool success){reports[handle]=Status=report;return success;}
 public static void Watch(Window window,Action refresh)
 {
  var source=HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);if(source==null)return;
  bool queued=false,closed=false;var watchedHandle=source.Handle;
  nint Hook(nint hwnd,int message,nint wParam,nint lParam,ref bool handled)
  {
   if(!closed&&!queued&&(message is 0x031E or 0x031A or 0x001A))
   {
    queued=true;
    window.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ContextIdle,new Action(()=>{queued=false;if(!closed)refresh();}));
   }
   return 0;
  }
  source.AddHook(Hook);
  window.Closed+=(_,_)=>{closed=true;reports.Remove(watchedHandle);active.Remove(watchedHandle);systemAcrylic.Remove(watchedHandle);ReleaseHost(watchedHandle);try{source.RemoveHook(Hook);}catch(ObjectDisposedException){}};
 }
 static bool SetDwmAcrylic(nint handle)
 {
  SetAccent(handle,false);
  int material=3; // DWMSBT_TRANSIENTWINDOW: Desktop Acrylic, not opaque Mica.
  return DwmSetWindowAttribute(handle,38,ref material,sizeof(int))==0&&DwmGetWindowAttribute(handle,38,out var selected,sizeof(int))==0&&selected==material;
 }
 static readonly Dictionary<nint,HostBackdropSurface> hostSurfaces=new();
 static bool SetHost(Window window,nint handle)
 {
  ReleaseHost(handle);
  if(!OperatingSystem.IsWindowsVersionAtLeast(10,0,22000))return false;
  SetAccent(handle,false);int none=1;DwmSetWindowAttribute(handle,38,ref none,sizeof(int));
  try{hostSurfaces[handle]=new HostBackdropSurface(window);return true;}
  catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("Host backdrop indisponível; tentando Acrylic.",ex);return false;}
 }
 public static void SetTint(Window window,double opacity)
 {if(hostSurfaces.TryGetValue(new WindowInteropHelper(window).Handle,out var surface))surface.SetTint(opacity);}
 static void ReleaseHost(nint handle)
 {if(hostSurfaces.Remove(handle,out var surface))try{surface.Dispose();}catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("Liberando superfície de vidro.",ex);}}
 static bool SetLegacy(nint handle)
 {
  int none=1;DwmSetWindowAttribute(handle,38,ref none,sizeof(int));
  return SetAccent(handle,true);
 }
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
   var accent=new Accent{State=enabled?(OperatingSystem.IsWindowsVersionAtLeast(10,0,22621)?4:3):0,Flags=enabled?4:0,Color=enabled?0x10080808u:0};
   Marshal.StructureToPtr(accent,memory,false);
   var data=new CompositionData{Attribute=19,Data=memory,Size=(nuint)Marshal.SizeOf<Accent>()};
   return SetWindowCompositionAttribute(handle,ref data);
  }
  catch(EntryPointNotFoundException){return false;}
  finally{Marshal.FreeHGlobal(memory);}
 }
 static void Reset(Window window,nint handle)
 {
  ReleaseHost(handle);
  systemAcrylic.Remove(handle);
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
 public static bool Apply(Window window,bool enabled,bool refresh=false,bool clear=false)
 {
  var handle=new WindowInteropHelper(window).Handle;if(handle==0){return Report(handle,"Aguardando a janela.",false);}
  if(!enabled){Reset(window,handle);return Report(handle,"Fundo sólido: opção desativada ou conteúdo sem efeito de vidro.",false);}
  if(!OperatingSystem.IsWindowsVersionAtLeast(10,0,17763)){Reset(window,handle);return Report(handle,"Fundo sólido: esta versão do Windows não é compatível.",false);}
  try
  {
   var raw=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","EnableTransparency",1);
   if(SystemParameters.HighContrast||raw is int preference&&preference==0)
   {Reset(window,handle);return Report(handle,SystemParameters.HighContrast?"Fundo sólido: alto contraste ativado.":"Fundo sólido: ative Efeitos de transparência em Configurações → Personalização → Cores do Windows.",false);}
   if(DwmIsCompositionEnabled(out bool composition)!=0||!composition){Reset(window,handle);return Report(handle,"Fundo sólido: composição do Windows indisponível.",false);}
   if(!refresh&&active.TryGetValue(handle,out var current)){return Report(handle,current,true);}
   ReleaseHost(handle);
   // Register the attempt before native changes, so partial failure is also rolled back.
   active[handle]="Preparando desfoque.";
   int none=1;DwmSetWindowAttribute(handle,38,ref none,sizeof(int));
   int dark=1;DwmSetWindowAttribute(handle,20,ref dark,sizeof(int));
   var chrome=WindowChrome.GetWindowChrome(window);if(chrome!=null)chrome.GlassFrameThickness=new Thickness(-1);
   var source=HwndSource.FromHwnd(handle);if(source?.CompositionTarget!=null)source.CompositionTarget.BackgroundColor=Colors.Transparent;
   var margins=new Margins(-1);if(DwmExtendFrameIntoClientArea(handle,ref margins)!=0){Reset(window,handle);return Report(handle,"Fundo sólido: não foi possível preparar a superfície transparente.",false);}
   var engine=BackdropPolicy.Select(Environment.OSVersion.Version.Build,clear,()=>SetHost(window,handle),()=>SetDwmAcrylic(handle),()=>SetLegacy(handle));
   if(engine==BackdropPolicy.Engine.None)
   {Reset(window,handle);return Report(handle,"Fundo sólido: o Windows recusou os mecanismos de desfoque.",false);}
   if(engine==BackdropPolicy.Engine.DwmAcrylic)systemAcrylic.Add(handle);else systemAcrylic.Remove(handle);
   string mode=engine==BackdropPolicy.Engine.HostBrush
    ?"Vidro suave solicitado pelo HostBackdropBrush do Windows 11, sem grafo adicional de Acrylic."
    :engine==BackdropPolicy.Engine.DwmAcrylic
    ?"Windows 11: Desktop Acrylic solicitado via DWM (atributo de material conferido)."
    :"Desfoque solicitado pelo método de compatibilidade Accent.";
   active[handle]=mode;
   return Report(handle,mode+" O resultado visual depende do compositor e das preferências do sistema.",true);
  }
  catch(Exception ex)when(ex is not OutOfMemoryException){AppLog.Write("Efeito indisponível; usando fundo sólido.",ex);Reset(window,handle);return Report(handle,"Fundo sólido: falha ao configurar a composição. Consulte o registro do aplicativo.",false);}
 }
}
