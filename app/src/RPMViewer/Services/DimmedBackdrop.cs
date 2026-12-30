using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;
namespace RPMViewer.Services;
/// <summary>No-blur compositor tint. Do not turn a WPF/D3D HWND into a legacy
/// SetLayeredWindowAttributes window: that path can leave its surface opaque/black.</summary>
internal static class DimmedBackdrop
{
 [StructLayout(LayoutKind.Sequential)] struct Margins {public int Left,Right,Top,Bottom;public Margins(int n){Left=Right=Top=Bottom=n;}}
 [StructLayout(LayoutKind.Sequential)] struct Accent {public int State,Flags;public uint Color;public int Animation;}
 [StructLayout(LayoutKind.Sequential)] struct CompositionData {public int Attribute;public nint Data;public nuint Size;}
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SetWindowCompositionAttribute(nint hwnd,ref CompositionData data);
 [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(nint hwnd,ref Margins margins);
 [DllImport("dwmapi.dll")] static extern int DwmIsCompositionEnabled([MarshalAs(UnmanagedType.Bool)] out bool enabled);
 static readonly HashSet<Window> active=new();
 static readonly Dictionary<Window,string> reports=new();
 public static bool IsActive(Window window)=>active.Contains(window);
 public static string Describe(Window window)=>reports.TryGetValue(window,out var text)?text:"Fundo sem desfoque ainda não aplicado.";
 static bool SetTint(nint hwnd,bool enabled,double percent)
 {
  var accent=new Accent{State=enabled?2:0,Color=enabled?MediaStageLayout.DimTint(percent):0}; // ACCENT_ENABLE_TRANSPARENTGRADIENT, not blur states 3/4.
  var memory=Marshal.AllocHGlobal(Marshal.SizeOf<Accent>());
  try{Marshal.StructureToPtr(accent,memory,false);var data=new CompositionData{Attribute=19,Data=memory,Size=(nuint)Marshal.SizeOf<Accent>()};return SetWindowCompositionAttribute(hwnd,ref data);}
  finally{Marshal.FreeHGlobal(memory);}
 }
 static void Reset(Window window,nint hwnd)
 {
  if(!active.Remove(window))return;
  SetTint(hwnd,false,0);var margins=new Margins(0);DwmExtendFrameIntoClientArea(hwnd,ref margins);
  var chrome=WindowChrome.GetWindowChrome(window);if(chrome!=null)chrome.GlassFrameThickness=new Thickness(0);
  var source=HwndSource.FromHwnd(hwnd);if(source?.CompositionTarget!=null)source.CompositionTarget.BackgroundColor=Colors.Black;
 }
 public static bool Apply(Window window,bool enabled,double percent=60)
 {
  var hwnd=new WindowInteropHelper(window).Handle;if(hwnd==0)return false;
  try
  {
   if(!enabled){Reset(window,hwnd);return false;}
   if(!reports.ContainsKey(window))window.Closed+=(_,_)=>{active.Remove(window);reports.Remove(window);};
   reports[window]="Preparando transparência sem desfoque.";
   if(DwmIsCompositionEnabled(out var composition)!=0||!composition)throw new InvalidOperationException("Composição do Windows indisponível.");
   var source=HwndSource.FromHwnd(hwnd);if(source?.CompositionTarget==null)throw new InvalidOperationException("Superfície WPF indisponível.");
   active.Add(window); // Roll back even if a later native operation fails.
   var chrome=WindowChrome.GetWindowChrome(window);if(chrome!=null)chrome.GlassFrameThickness=new Thickness(-1);
   source.CompositionTarget.BackgroundColor=Colors.Transparent;
   var margins=new Margins(-1);
   if(DwmExtendFrameIntoClientArea(hwnd,ref margins)!=0||!SetTint(hwnd,true,percent))throw new InvalidOperationException("O compositor recusou a transparência sem desfoque.");
   reports[window]="Transparência sem desfoque aplicada ao compositor; mídia opaca em camada separada.";return true;
  }
  catch(Exception ex)when(ex is not OutOfMemoryException)
  {
   try{Reset(window,hwnd);}catch(Exception reset)when(reset is not OutOfMemoryException){AppLog.Write("Restaurando superfície do fundo.",reset);}
   reports[window]="Fundo sólido: "+ex.Message;AppLog.Write(reports[window],ex);return false;
  }
 }
}
