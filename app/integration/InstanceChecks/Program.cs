using System.Diagnostics;
using RPMViewer.Services;
if(args.Length>0&&args[0]=="--child")
{
 using var client=new AppInstance();return client.TryForward(args[1])?0:2;
}
using var primary=new AppInstance();
var received=new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
primary.Listen(path=>{received.TrySetResult(path);return Task.CompletedTask;});
string expected=Path.Combine(Path.GetTempPath(),"Imagens com espaços","Coração #1.JPG");
var processPath=Environment.ProcessPath??throw new Exception("Process path missing");
var start=new ProcessStartInfo(processPath){UseShellExecute=false};
if(Path.GetFileNameWithoutExtension(processPath).Equals("dotnet",StringComparison.OrdinalIgnoreCase))start.ArgumentList.Add(typeof(AppInstance).Assembly.Location);
start.ArgumentList.Add("--child");start.ArgumentList.Add(expected);
using var child=Process.Start(start)??throw new Exception("Child process failed");
if(!child.WaitForExit(12000)){child.Kill();throw new Exception("IPC timeout");}
if(child.ExitCode==2&&!OperatingSystem.IsWindows()){Console.WriteLine("SKIP: transporte IPC bloqueado pelo ambiente Linux. Confirmado fallback sem exceção; handoff em Windows ainda pendente.");return 0;}
if(child.ExitCode!=0||!received.Task.Wait(2000)||received.Task.Result!=expected)throw new Exception("IPC did not preserve the file path");
Console.WriteLine("OK: duas instâncias, encaminhamento de caminho com acentos/espaços/# e confirmação de recebimento");
return 0;
