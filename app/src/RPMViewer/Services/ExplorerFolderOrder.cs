using System.IO;
using System.Runtime.InteropServices;
using System.Text;
namespace RPMViewer.Services;

/// <summary>Reads the displayed view order, not Folder.Items' namespace order.</summary>
internal static class ExplorerFolderOrder
{
 internal sealed record Snapshot(string[] Files,string Sort,bool Descending,nint Window);
 [ComImport,Guid("6D5140C1-7436-11CE-8034-00AA006009FA"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IServiceProvider { [PreserveSig] int QueryService(ref Guid service,ref Guid iid,out nint result); }
 [StructLayout(LayoutKind.Sequential)] struct PropertyKey { public Guid Format;public uint Id; }
 [StructLayout(LayoutKind.Sequential)] struct SortColumn {public PropertyKey Key;public int Direction;}
 [DllImport("user32.dll")] static extern nint GetForegroundWindow();
 [DllImport("shell32.dll")] static extern nint ILCombine(nint parent,nint child);
 [DllImport("shell32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)] [return:MarshalAs(UnmanagedType.Bool)] static extern bool SHGetPathFromIDListEx(nint pidl,StringBuilder path,uint size,uint flags);
 static readonly object gate=new();static Task<Snapshot?>? flight;static string? flightDirectory;static bool delivered;
 public static nint PreferredWindow {get;private set;}
 public static void CaptureOrigin(){PreferredWindow=GetForegroundWindow();}
 public static async Task<Snapshot?> TryReadAsync(string directory,CancellationToken token)
 {
  if(!OperatingSystem.IsWindows())return null;
  Task<Snapshot?> task;
  lock(gate)
  {
   if(flight is {IsCompleted:false}){if(!string.Equals(directory,flightDirectory,StringComparison.OrdinalIgnoreCase))return null;task=flight;}
   else if(flight is {IsCompleted:true}&&!delivered&&string.Equals(directory,flightDirectory,StringComparison.OrdinalIgnoreCase)){task=flight;delivered=true;}
   else
   {
    delivered=false;var completion=new TaskCompletionSource<Snapshot?>(TaskCreationOptions.RunContinuationsAsynchronously);
    task=flight=completion.Task;flightDirectory=directory;
    var thread=new Thread(()=>{try{completion.TrySetResult(Read(directory));}catch(Exception ex){AppLog.Write("Ordem do Explorador indisponível; usando ordenação da pasta.",ex);completion.TrySetResult(null);}}){IsBackground=true,Name="RPM Explorer order"};
    thread.SetApartmentState(ApartmentState.STA);thread.Start();
   }
  }
  try{var result=await task.WaitAsync(TimeSpan.FromMilliseconds(1200),token);lock(gate)if(ReferenceEquals(flight,task))delivered=true;return result;}
  catch(TimeoutException){return null;}
 }
 static void Release(object? value){if(value!=null&&Marshal.IsComObject(value))Marshal.ReleaseComObject(value);}
 static Snapshot? Read(string directory)
 {
  object? shell=null,windows=null;Snapshot? chosen=null;
  try
  {
   var type=Type.GetTypeFromProgID("Shell.Application");if(type==null)return null;
   shell=Activator.CreateInstance(type);if(shell==null)return null;windows=((dynamic)shell).Windows();
   int count=((dynamic)windows).Count;
   for(int i=0;i<count;i++)
   {
    object? browser=null,document=null,folder=null,self=null;
    try
    {
     browser=((dynamic)windows).Item(i);document=((dynamic)browser).Document;folder=((dynamic)document).Folder;self=((dynamic)folder).Self;
     string path=((dynamic)self).Path;
     if(!string.Equals(Path.TrimEndingDirectorySeparator(path),Path.TrimEndingDirectorySeparator(directory),StringComparison.OrdinalIgnoreCase))continue;
     nint hwnd=(nint)(long)((dynamic)browser).HWND;
     var read=ReadView(browser,directory,hwnd);if(read==null)continue;
     chosen=read;if(hwnd==PreferredWindow)break;
    }
    catch(Exception ex)when(ex is COMException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException or InvalidCastException){}
    finally{Release(self);Release(folder);Release(document);Release(browser);}
   }
   return chosen;
  }
  finally{Release(windows);Release(shell);}
 }
 static unsafe Snapshot? ReadView(object browser,string directory,nint window)
 {
  nint shellBrowser=0,view=0,folderView=0,enumerator=0,parent=0,view2=0,persist=0;
  try
  {
   var service=new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837");var browserId=new Guid("000214E2-0000-0000-C000-000000000046");
   if(((IServiceProvider)browser).QueryService(ref service,ref browserId,out shellBrowser)<0)return null;
   var getView=(delegate* unmanaged[Stdcall]<nint,nint*,int>)(*(nint**)shellBrowser)[15];
   if(getView(shellBrowser,&view)<0)return null;
   var folderId=new Guid("CDE725B0-CCC9-4519-917E-325D72FAB4CE");if(Marshal.QueryInterface(view,ref folderId,out folderView)<0)return null;
   var enumId=new Guid("000214F2-0000-0000-C000-000000000046");
   var items=(delegate* unmanaged[Stdcall]<nint,uint,Guid*,nint*,int>)(*(nint**)folderView)[8];
   if(items(folderView,0x80000002,&enumId,&enumerator)<0)return null; // SVGIO_ALLVIEW | SVGIO_FLAG_VIEWORDER
   // A Windows 11 frame may contain several tabs: verify the active view's folder.
   var persistId=new Guid("1AC3D9F0-175C-11D1-95BE-00609797EA4F");
   var getFolder=(delegate* unmanaged[Stdcall]<nint,Guid*,nint*,int>)(*(nint**)folderView)[5];
   if(getFolder(folderView,&persistId,&persist)<0)return null;
   var getCurrent=(delegate* unmanaged[Stdcall]<nint,nint*,int>)(*(nint**)persist)[5];
   if(getCurrent(persist,&parent)<0)return null;
   var folderPath=new StringBuilder(32768);
   if(!SHGetPathFromIDListEx(parent,folderPath,32768,0)||!string.Equals(Path.TrimEndingDirectorySeparator(folderPath.ToString()),Path.TrimEndingDirectorySeparator(directory),StringComparison.OrdinalIgnoreCase))return null;
   var next=(delegate* unmanaged[Stdcall]<nint,uint,nint*,uint*,int>)(*(nint**)enumerator)[3];
   var files=new List<string>();var text=new StringBuilder(32768);nint relative=0;uint fetched=0;
   while(next(enumerator,1,&relative,&fetched)==0&&fetched==1)
   {
    nint absolute=0;
    try
    {
     absolute=ILCombine(parent,relative);text.Clear();
     if(absolute!=0&&SHGetPathFromIDListEx(absolute,text,32768,0)){string path=text.ToString();if(FileNavigation.IsVisualMedia(path)&&File.Exists(path))files.Add(path);}
    }
    finally{if(absolute!=0)Marshal.FreeCoTaskMem(absolute);Marshal.FreeCoTaskMem(relative);relative=0;}
   }
   string sort="Name";bool descending=false;
   var view2Id=new Guid("1AF3A467-214F-4298-908E-06B03E0B39F9");
   if(Marshal.QueryInterface(view,ref view2Id,out view2)>=0)
   {
    var getSort=(delegate* unmanaged[Stdcall]<nint,SortColumn*,int,int>)(*(nint**)view2)[28];
    SortColumn column=default;
    if(getSort(view2,&column,1)>=0&&column.Key.Format==new Guid("B725F130-47EF-101A-A5F1-02608C9EEBAC"))
    {sort=column.Key.Id switch{14=>"Modified",15=>"Created",12=>"Size",4=>"Type",10=>"Name",_=>"Name"};descending=column.Direction<0;}
   }
   return new(files.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),sort,descending,window);
  }
  finally{foreach(var p in new[]{view2,enumerator,parent,persist,folderView,view,shellBrowser})if(p!=0){if(p==parent)Marshal.FreeCoTaskMem(p);else Marshal.Release(p);}}
 }
}
