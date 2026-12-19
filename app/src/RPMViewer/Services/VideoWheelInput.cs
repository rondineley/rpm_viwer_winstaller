using System.ComponentModel;
using System.Runtime.InteropServices;
namespace RPMViewer.Services;

/// <summary>Bridges wheel input over LibVLC's child HWND and WPF's separate overlay HWND.
/// The hook owns a message thread, never calls the renderer, and only consumes wheel/drag
/// over the visible video of the foreground owner. Other input is always forwarded.</summary>
internal sealed class VideoWheelInput : IDisposable
{
 internal sealed record Region(nint Owner,int Left,int Top,int Right,int Bottom,bool CanDrag=false,Region? Exclude=null);
 internal readonly record struct Input(int Kind,int Delta,int X,int Y); // 0 wheel, 1 down, 2 move, 3 up, 4 cancel
 readonly VideoDragState drag=new();
 Region? region;
 readonly Action<Input> deliver;
 readonly Thread thread;
 readonly HookProc callback;
 volatile bool stopping;
 uint threadId;
 nint hook;
 public VideoWheelInput(Action<Input> deliver)
 {
  this.deliver=deliver;callback=Mouse;
  thread=new Thread(Run){IsBackground=true,Name="RPM video wheel"};thread.Start();
 }
 public void SetRegion(Region? value)=>Volatile.Write(ref region,value);
 void Run()
 {
  try
  {
   // Create the message queue before publishing its ID, so Dispose can always wake it.
   PeekMessage(out _,0,0,0,0);
   Volatile.Write(ref threadId,GetCurrentThreadId());
   if(stopping)return;
   hook=SetWindowsHookEx(14,callback,GetModuleHandle(null),0);
   if(hook==0){AppLog.Write("Não foi possível ativar a roda sobre o vídeo.",new Win32Exception(Marshal.GetLastWin32Error()));return;}
   while(!stopping&&GetMessage(out var message,0,0,0)>0){TranslateMessage(ref message);DispatchMessage(ref message);}
  }
  catch(Exception ex){AppLog.Write("Falha no encaminhamento da roda do vídeo.",ex);}
  finally{if(hook!=0){UnhookWindowsHookEx(hook);hook=0;}}
 }
 nint Mouse(int code,nint message,nint data)
 {
  try
  {
  if(code>=0&&!stopping&&(message==0x020A||(message==0x0200&&drag.Owner!=0)||message==0x0201||message==0x0202))
  {
   var target=Volatile.Read(ref region);
   if(target!=null||drag.Owner!=0)
   {
    var input=Marshal.PtrToStructure<MouseInput>(data);
    var foreground=GetForegroundWindow();
    bool Owns(nint owner)=>owner!=0&&(foreground==owner||GetAncestor(foreground,3)==owner)&&IsWindowEnabled(owner);
    void Send(int kind,int delta=0)=>deliver(new Input(kind,delta,input.Point.X,input.Point.Y));
    var underMouse=WindowFromPoint(input.Point);
    var root=GetAncestor(underMouse,2);
    if(drag.Owner!=0)
    {
     var decision=drag.Route((uint)message,target!=null&&Owns(drag.Owner),underMouse==drag.Owner||root==drag.Owner,message!=0x0200||(GetAsyncKeyState(1)&0x8000)!=0);
     if(decision.Kind==VideoDragState.Action.Cancel)Send(4);
     else if(decision.Kind==VideoDragState.Action.End)Send(3);
     else if(decision.Kind==VideoDragState.Action.Move)Send(2);
     if(decision.Consume)return 1;
     if(decision.Kind==VideoDragState.Action.Move)return CallNextHookEx(hook,code,message,data);
    }
    if(target!=null&&Owns(target.Owner))
    {
     bool Inside(Region r)=>PlaybackControls.WheelInside(input.Point.X,input.Point.Y,r.Left,r.Top,r.Right,r.Bottom);
     if(Inside(target)&&(target.Exclude==null||!Inside(target.Exclude))&&(underMouse==target.Owner||root==target.Owner))
     {
      if(message==0x020A){int delta=PlaybackControls.WheelDelta(input.Data);if(delta!=0){Send(0,delta);return 1;}}
      if(message==0x0201&&target.CanDrag){drag.Start(target.Owner);Send(1);return 1;}
     }
    }
   }
  }
  }
  catch(Exception ex){drag.Cancel();AppLog.Write("Falha no gesto de vídeo.",ex);}
  return CallNextHookEx(hook,code,message,data);
 }
 public void Dispose()
 {
  stopping=true;Volatile.Write(ref region,null);var id=Volatile.Read(ref threadId);
  if(id!=0)PostThreadMessage(id,0x0012,0,0);
 }
 [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate nint HookProc(int code,nint message,nint data);
 [StructLayout(LayoutKind.Sequential)] struct Point {public int X,Y;}
 [StructLayout(LayoutKind.Sequential)] struct MouseInput {public Point Point;public uint Data,Flags,Time;public nuint Extra;}
 [StructLayout(LayoutKind.Sequential)] struct Message {public nint Window;public uint Id;public nuint WParam;public nint LParam;public uint Time;public Point Point;public uint Private;}
 [DllImport("user32.dll",EntryPoint="SetWindowsHookExW",SetLastError=true)] static extern nint SetWindowsHookEx(int id,HookProc callback,nint module,uint thread);
 [DllImport("user32.dll")] static extern nint CallNextHookEx(nint hook,int code,nint message,nint data);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool UnhookWindowsHookEx(nint hook);
 [DllImport("user32.dll")] static extern nint GetForegroundWindow();
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")] static extern nint WindowFromPoint(Point point);
 [DllImport("user32.dll")] static extern nint GetAncestor(nint window,uint flags);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool IsWindowEnabled(nint window);
 [DllImport("kernel32.dll",EntryPoint="GetModuleHandleW",CharSet=CharSet.Unicode)] static extern nint GetModuleHandle(string? name);
 [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
 [DllImport("user32.dll",EntryPoint="PeekMessageW")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool PeekMessage(out Message message,nint window,uint min,uint max,uint remove);
 [DllImport("user32.dll",EntryPoint="GetMessageW")] static extern int GetMessage(out Message message,nint window,uint min,uint max);
 [DllImport("user32.dll")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool TranslateMessage(ref Message message);
 [DllImport("user32.dll",EntryPoint="DispatchMessageW")] static extern nint DispatchMessage(ref Message message);
 [DllImport("user32.dll",EntryPoint="PostThreadMessageW")] [return:MarshalAs(UnmanagedType.Bool)] static extern bool PostThreadMessage(uint thread,uint message,nuint wParam,nint lParam);
}
