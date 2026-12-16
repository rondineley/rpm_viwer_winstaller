#define NOMINMAX
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <commctrl.h>
#include <commdlg.h>
#include <bcrypt.h>
#include <objbase.h>
#include <string>
#include <vector>
#include <stdexcept>
#include <cstring>
#pragma pack(push,1)
struct Footer{char magic[8];DWORD version;ULONGLONG offset,first,second;BYTE sha256[32];};
#pragma pack(pop)
static_assert(sizeof(Footer)==68,"footer layout");
static HWND windowHandle,statusHandle,progressHandle,cancelHandle;
static HANDLE cancellation;
static volatile LONG busy=1,childRunning=0;
static std::wstring selfPath,dataPath;
static Footer footer;
struct Handle{HANDLE h=INVALID_HANDLE_VALUE;~Handle(){if(h!=INVALID_HANDLE_VALUE&&h)CloseHandle(h);}};
static bool Canceled(){return WaitForSingleObject(cancellation,0)==WAIT_OBJECT_0;}
static std::runtime_error Error(const char* text){return std::runtime_error(text);}
static DWORD WINAPI Prepare(void*){
 std::wstring directory,setup;BCRYPT_ALG_HANDLE algorithm=nullptr;BCRYPT_HASH_HANDLE hash=nullptr;int outcome=1;std::vector<BYTE> hashObject;
 try{
  Handle first,second;first.h=CreateFileW(selfPath.c_str(),GENERIC_READ,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr);second.h=CreateFileW(dataPath.c_str(),GENERIC_READ,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr);
  if(first.h==INVALID_HANDLE_VALUE||second.h==INVALID_HANDLE_VALUE)throw Error("Nao foi possivel ler os dois arquivos. Mantenha o instalador e o arquivo Dados.bin na mesma pasta.");
  LARGE_INTEGER size;if(!GetFileSizeEx(second.h,&size)||static_cast<ULONGLONG>(size.QuadPart)!=footer.second)throw Error("O arquivo Dados.bin esta incompleto ou pertence a outra versao. Baixe novamente as duas partes da mesma versao.");
  wchar_t temporary[32768],id[40];if(!GetTempPathW(32768,temporary))throw Error("Pasta temporaria indisponivel.");GUID guid;if(FAILED(CoCreateGuid(&guid)))throw Error("Nao foi possivel preparar uma pasta temporaria.");StringFromGUID2(guid,id,40);directory=std::wstring(temporary)+L"RPMViewer-Setup-"+id;
  if(!CreateDirectoryW(directory.c_str(),nullptr))throw Error("Nao foi possivel criar uma pasta temporaria gravavel.");setup=directory+L"\\RPMViewer-Completo.exe";
  Handle output;output.h=CreateFileW(setup.c_str(),GENERIC_WRITE,0,nullptr,CREATE_NEW,FILE_ATTRIBUTE_TEMPORARY,nullptr);if(output.h==INVALID_HANDLE_VALUE)throw Error("Nao foi possivel preparar o instalador temporario.");
  DWORD objectSize=0,copied=0;if(BCryptOpenAlgorithmProvider(&algorithm,BCRYPT_SHA256_ALGORITHM,nullptr,0)<0||BCryptGetProperty(algorithm,BCRYPT_OBJECT_LENGTH,reinterpret_cast<PUCHAR>(&objectSize),sizeof(objectSize),&copied,0)<0)throw Error("Verificacao SHA-256 indisponivel.");
  hashObject.resize(objectSize);std::vector<BYTE> buffer(1048576);if(BCryptCreateHash(algorithm,&hash,hashObject.data(),objectSize,nullptr,0,0)<0)throw Error("Nao foi possivel iniciar a verificacao.");
  ULONGLONG writtenTotal=0,total=footer.first+footer.second;
  auto Copy=[&](HANDLE input,ULONGLONG offset,ULONGLONG remaining){LARGE_INTEGER position;position.QuadPart=offset;if(!SetFilePointerEx(input,position,nullptr,FILE_BEGIN))throw Error("Falha ao ler uma parte do pacote.");while(remaining){if(Canceled())throw Error("Preparacao cancelada. Nenhum documento foi alterado.");DWORD request=static_cast<DWORD>(remaining>buffer.size()?buffer.size():remaining),read=0,written=0;if(!ReadFile(input,buffer.data(),request,&read,nullptr)||read!=request)throw Error("Uma das partes esta incompleta.");if(BCryptHashData(hash,buffer.data(),read,0)<0||!WriteFile(output.h,buffer.data(),read,&written,nullptr)||written!=read)throw Error("Falha ao preparar o pacote. Verifique o espaco livre em disco.");remaining-=read;writtenTotal+=read;SendMessageW(progressHandle,PBM_SETPOS,static_cast<WPARAM>(writtenTotal*10000/total),0);}};
  Copy(first.h,footer.offset,footer.first);Copy(second.h,0,footer.second);
  BYTE actual[32];if(BCryptFinishHash(hash,actual,sizeof(actual),0)<0||memcmp(actual,footer.sha256,32))throw Error("A verificacao SHA-256 falhou. As partes podem estar incompletas, alteradas ou ser de versoes diferentes. O pacote nao foi executado.");
  CloseHandle(output.h);output.h=INVALID_HANDLE_VALUE;if(Canceled())throw Error("Preparacao cancelada.");
  SetWindowTextW(statusHandle,L"Pacote conferido. Conclua as etapas na janela do instalador RPM Viewer.");InterlockedExchange(&childRunning,1);EnableWindow(cancelHandle,FALSE);
  STARTUPINFOW start={};start.cb=sizeof(start);PROCESS_INFORMATION process={};std::wstring command=L"\""+setup+L"\"";
  if(!CreateProcessW(setup.c_str(),command.data(),nullptr,nullptr,FALSE,0,nullptr,directory.c_str(),&start,&process))throw Error("Nao foi possivel abrir o instalador completo.");
  Handle running,thread;running.h=process.hProcess;thread.h=process.hThread;WaitForSingleObject(running.h,INFINITE);outcome=0;
  SetWindowTextW(statusHandle,L"O instalador foi encerrado. Confira nele se a configuração terminou ou se o Windows solicitou reinício.");
 }catch(const std::exception& error){std::string message(error.what());int length=MultiByteToWideChar(CP_UTF8,0,message.c_str(),-1,nullptr,0);std::vector<wchar_t> wide(length);MultiByteToWideChar(CP_UTF8,0,message.c_str(),-1,wide.data(),length);SetWindowTextW(statusHandle,wide.data());}
 if(hash)BCryptDestroyHash(hash);if(algorithm)BCryptCloseAlgorithmProvider(algorithm,0);
 if(!setup.empty()){for(int attempt=0;attempt<5;attempt++){if(DeleteFileW(setup.c_str()))break;Sleep(100);}}if(!directory.empty())RemoveDirectoryW(directory.c_str());
 InterlockedExchange(&childRunning,0);InterlockedExchange(&busy,0);PostMessageW(windowHandle,WM_APP+1,outcome,0);return 0;
}
static LRESULT CALLBACK WindowProc(HWND hwnd,UINT message,WPARAM w,LPARAM l){
 if(message==WM_COMMAND&&LOWORD(w)==2||message==WM_CLOSE){if(childRunning){MessageBoxW(hwnd,L"Conclua ou cancele na janela do instalador RPM Viewer que está aberta.",L"Instalação em andamento",MB_OK|MB_ICONINFORMATION);}else if(busy){SetEvent(cancellation);SetWindowTextW(statusHandle,L"Cancelando a preparação…");EnableWindow(cancelHandle,FALSE);}else DestroyWindow(hwnd);return 0;}
 if(message==WM_APP+1){SetWindowTextW(cancelHandle,L"Fechar");EnableWindow(cancelHandle,TRUE);return 0;}
 if(message==WM_DESTROY){PostQuitMessage(0);return 0;}return DefWindowProcW(hwnd,message,w,l);
}
int WINAPI wWinMain(HINSTANCE instance,HINSTANCE,PWSTR,int show){
 wchar_t path[32768];DWORD count=GetModuleFileNameW(nullptr,path,32768);if(!count||count>=32768)return 2;selfPath.assign(path,count);auto folder=selfPath.substr(0,selfPath.find_last_of(L"\\"));dataPath=folder+L"\\RPMViewer-0.9.7-Dados.bin";
 Handle own;own.h=CreateFileW(selfPath.c_str(),GENERIC_READ,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr);LARGE_INTEGER size,position;DWORD read=0;position.QuadPart=-static_cast<LONGLONG>(sizeof(Footer));
 if(own.h==INVALID_HANDLE_VALUE||!GetFileSizeEx(own.h,&size)||!SetFilePointerEx(own.h,position,nullptr,FILE_END)||!ReadFile(own.h,&footer,sizeof(footer),&read,nullptr)||read!=sizeof(footer)||memcmp(footer.magic,"RPMSETUP",8)||footer.version!=1||footer.first==0||footer.second==0||footer.first+footer.second>2147483648ull||footer.offset+footer.first+sizeof(Footer)!=static_cast<ULONGLONG>(size.QuadPart)){
  MessageBoxW(nullptr,L"O instalador está incompleto. Baixe novamente RPMViewer-0.9.7-Instalar.exe.",L"RPM Viewer",MB_OK|MB_ICONERROR);return 3;
 }
 if(GetFileAttributesW(dataPath.c_str())==INVALID_FILE_ATTRIBUTES){wchar_t selected[32768]={};OPENFILENAMEW dialog={};dialog.lStructSize=sizeof(dialog);dialog.hInstance=instance;dialog.lpstrFile=selected;dialog.nMaxFile=32768;dialog.lpstrFilter=L"Arquivo de dados RPM Viewer (*.bin)\0*.bin\0\0";dialog.lpstrTitle=L"Selecione RPMViewer-0.9.7-Dados.bin (a segunda parte do download)";dialog.lpstrInitialDir=folder.c_str();dialog.Flags=OFN_FILEMUSTEXIST|OFN_PATHMUSTEXIST|OFN_NOCHANGEDIR;if(!GetOpenFileNameW(&dialog))return 1;dataPath=selected;}
 INITCOMMONCONTROLSEX controls={sizeof(controls),ICC_PROGRESS_CLASS};InitCommonControlsEx(&controls);WNDCLASSW cls={};cls.lpfnWndProc=WindowProc;cls.hInstance=instance;cls.hIcon=LoadIconW(instance,MAKEINTRESOURCEW(101));cls.hCursor=LoadCursorW(nullptr,MAKEINTRESOURCEW(32512));cls.hbrBackground=reinterpret_cast<HBRUSH>(COLOR_WINDOW+1);cls.lpszClassName=L"RPMViewerBundle";RegisterClassW(&cls);
 int x=(GetSystemMetrics(SM_CXSCREEN)-620)/2,y=(GetSystemMetrics(SM_CYSCREEN)-240)/2;
 windowHandle=CreateWindowExW(0,cls.lpszClassName,L"RPM Viewer 0.9.7 · Preparar instalação completa",WS_OVERLAPPED|WS_CAPTION|WS_SYSMENU|WS_MINIMIZEBOX,x,y,620,240,nullptr,nullptr,instance,nullptr);
 auto font=reinterpret_cast<HFONT>(GetStockObject(DEFAULT_GUI_FONT));
 statusHandle=CreateWindowW(L"STATIC",L"Reunindo as duas partes e verificando a integridade. Não é necessário instalar o LibreOffice separadamente. Mantenha pelo menos 8 GB livres para instalação e temporários.",WS_CHILD|WS_VISIBLE,22,20,570,80,windowHandle,nullptr,instance,nullptr);SendMessageW(statusHandle,WM_SETFONT,reinterpret_cast<WPARAM>(font),TRUE);
 progressHandle=CreateWindowW(PROGRESS_CLASSW,L"",WS_CHILD|WS_VISIBLE,22,108,570,20,windowHandle,nullptr,instance,nullptr);SendMessageW(progressHandle,PBM_SETRANGE32,0,10000);
 cancelHandle=CreateWindowW(L"BUTTON",L"Cancelar",WS_CHILD|WS_VISIBLE|BS_PUSHBUTTON,482,145,110,30,windowHandle,reinterpret_cast<HMENU>(2),instance,nullptr);SendMessageW(cancelHandle,WM_SETFONT,reinterpret_cast<WPARAM>(font),TRUE);
 cancellation=CreateEventW(nullptr,TRUE,FALSE,nullptr);ShowWindow(windowHandle,show);UpdateWindow(windowHandle);Handle worker;worker.h=CreateThread(nullptr,0,Prepare,nullptr,0,nullptr);if(!worker.h){InterlockedExchange(&busy,0);SetWindowTextW(statusHandle,L"Não foi possível preparar a instalação.");}
 MSG message;while(GetMessageW(&message,nullptr,0,0)>0){TranslateMessage(&message);DispatchMessageW(&message);}if(cancellation)CloseHandle(cancellation);return 0;
}
