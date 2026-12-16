#define NOMINMAX
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <shlobj.h>
#include <propsys.h>
#include <thumbcache.h>
#include <wincodec.h>
#include <string>
#include <vector>
#include <algorithm>
#include <new>
static HMODULE moduleHandle;
static const IID ThumbnailInterface={0xe357fccd,0xa995,0x4576,{0xb0,0x1f,0x23,0x46,0x30,0x15,0x4e,0x96}};
static LONG objects=0;
struct Format {const wchar_t* extension; unsigned id;};
static const Format formats[]={
#include "formats.inc"
};
static CLSID ClassId(unsigned id){return {0x8A75C100,0x7686,0x4A6C,{0xA1,0x86,0,0,0,0,static_cast<BYTE>(id>>8),static_cast<BYTE>(id)}};}
static void Cleanup(const std::wstring& directory){WIN32_FIND_DATAW f;HANDLE h=FindFirstFileW((directory+L"\\*").c_str(),&f);if(h!=INVALID_HANDLE_VALUE){do{if(!wcscmp(f.cFileName,L".")||!wcscmp(f.cFileName,L".."))continue;auto p=directory+L"\\"+f.cFileName;if(f.dwFileAttributes&FILE_ATTRIBUTE_DIRECTORY){if(f.dwFileAttributes&FILE_ATTRIBUTE_REPARSE_POINT)RemoveDirectoryW(p.c_str());else Cleanup(p);}else{SetFileAttributesW(p.c_str(),FILE_ATTRIBUTE_NORMAL);DeleteFileW(p.c_str());}}while(FindNextFileW(h,&f));FindClose(h);}RemoveDirectoryW(directory.c_str());}
static void CleanupStale(const std::wstring& root){
 WIN32_FIND_DATAW file;HANDLE found=FindFirstFileW((root+L"\\*").c_str(),&file);if(found==INVALID_HANDLE_VALUE)return;
 FILETIME now;GetSystemTimeAsFileTime(&now);ULARGE_INTEGER current;current.LowPart=now.dwLowDateTime;current.HighPart=now.dwHighDateTime;int checked=0;
 do{if(++checked>100)break;if(!(file.dwFileAttributes&FILE_ATTRIBUTE_DIRECTORY)||(file.dwFileAttributes&FILE_ATTRIBUTE_REPARSE_POINT))continue;CLSID id;if(FAILED(CLSIDFromString(file.cFileName,&id)))continue;ULARGE_INTEGER time;time.LowPart=file.ftLastWriteTime.dwLowDateTime;time.HighPart=file.ftLastWriteTime.dwHighDateTime;if(current.QuadPart>time.QuadPart&&current.QuadPart-time.QuadPart>7200ull*10000000)Cleanup(root+L"\\"+file.cFileName);}while(FindNextFileW(found,&file));FindClose(found);
}
struct Work {std::wstring path;~Work(){if(!path.empty())Cleanup(path);}};
struct Handle {HANDLE h=nullptr;~Handle(){if(h&&h!=INVALID_HANDLE_VALUE)CloseHandle(h);} operator HANDLE()const{return h;}};
struct Permit {Handle semaphore;bool acquired=false;Permit(){semaphore.h=CreateSemaphoreW(nullptr,2,2,L"Local\\RPMViewer-ThumbnailSlots-v1");acquired=semaphore.h&&WaitForSingleObject(semaphore.h,500)==WAIT_OBJECT_0;}~Permit(){if(acquired)ReleaseSemaphore(semaphore.h,1,nullptr);}};
static HRESULT Decode(const wchar_t* path,HBITMAP* result){
 IWICImagingFactory* factory=nullptr;IWICBitmapDecoder* decoder=nullptr;IWICBitmapFrameDecode* frame=nullptr;IWICFormatConverter* converter=nullptr;
 HRESULT hr=CoCreateInstance(CLSID_WICImagingFactory,nullptr,CLSCTX_INPROC_SERVER,IID_PPV_ARGS(&factory));UINT w=0,h=0;
 if(SUCCEEDED(hr))hr=factory->CreateDecoderFromFilename(path,nullptr,GENERIC_READ,WICDecodeMetadataCacheOnLoad,&decoder);
 if(SUCCEEDED(hr))hr=decoder->GetFrame(0,&frame);if(SUCCEEDED(hr))hr=frame->GetSize(&w,&h);
 if(SUCCEEDED(hr)&&(!w||!h||w>1024||h>1024))hr=E_FAIL;
 if(SUCCEEDED(hr))hr=factory->CreateFormatConverter(&converter);
 if(SUCCEEDED(hr))hr=converter->Initialize(frame,GUID_WICPixelFormat32bppPBGRA,WICBitmapDitherTypeNone,nullptr,0,WICBitmapPaletteTypeCustom);
 if(SUCCEEDED(hr)){
  BITMAPINFO info={};info.bmiHeader.biSize=sizeof(BITMAPINFOHEADER);info.bmiHeader.biWidth=w;info.bmiHeader.biHeight=-static_cast<LONG>(h);info.bmiHeader.biPlanes=1;info.bmiHeader.biBitCount=32;info.bmiHeader.biCompression=BI_RGB;
  void* pixels=nullptr;HBITMAP bitmap=CreateDIBSection(nullptr,&info,DIB_RGB_COLORS,&pixels,nullptr,0);
  if(!bitmap)hr=E_OUTOFMEMORY;else{hr=converter->CopyPixels(nullptr,w*4,w*h*4,static_cast<BYTE*>(pixels));if(SUCCEEDED(hr))*result=bitmap;else DeleteObject(bitmap);}
 }
 if(converter)converter->Release();if(frame)frame->Release();if(decoder)decoder->Release();if(factory)factory->Release();return hr;
}
class Provider final:public IThumbnailProvider,public IInitializeWithStream {
 LONG refs=1;IStream* stream=nullptr;const wchar_t* extension;
 public:explicit Provider(const wchar_t* ext):extension(ext){InterlockedIncrement(&objects);}~Provider(){if(stream)stream->Release();InterlockedDecrement(&objects);}
 HRESULT STDMETHODCALLTYPE QueryInterface(REFIID iid,void** out)override{if(!out)return E_POINTER;*out=nullptr;if(iid==IID_IUnknown||iid==ThumbnailInterface)*out=static_cast<IThumbnailProvider*>(this);else if(iid==IID_IInitializeWithStream)*out=static_cast<IInitializeWithStream*>(this);else return E_NOINTERFACE;AddRef();return S_OK;}
 ULONG STDMETHODCALLTYPE AddRef()override{return InterlockedIncrement(&refs);}ULONG STDMETHODCALLTYPE Release()override{auto n=InterlockedDecrement(&refs);if(!n)delete this;return n;}
 HRESULT STDMETHODCALLTYPE Initialize(IStream* input,DWORD)override{if(!input)return E_INVALIDARG;if(stream)return HRESULT_FROM_WIN32(ERROR_ALREADY_INITIALIZED);stream=input;stream->AddRef();return S_OK;}
 HRESULT STDMETHODCALLTYPE GetThumbnail(UINT edge,HBITMAP* bitmap,WTS_ALPHATYPE* alpha)override{
  if(!bitmap||!alpha)return E_POINTER;*bitmap=nullptr;*alpha=WTSAT_UNKNOWN;if(!stream||edge==0)return E_INVALIDARG;edge=std::min(edge,512u);
  try{
   Permit permit;if(!permit.acquired)return HRESULT_FROM_WIN32(ERROR_BUSY);
   PWSTR low=nullptr;HRESULT hr=SHGetKnownFolderPath(FOLDERID_LocalAppDataLow,KF_FLAG_CREATE,nullptr,&low);if(FAILED(hr))return hr;
   std::wstring root=std::wstring(low)+L"\\RPMViewer";CoTaskMemFree(low);CreateDirectoryW(root.c_str(),nullptr);root+=L"\\ThumbnailWork";CreateDirectoryW(root.c_str(),nullptr);CleanupStale(root);
   GUID guid;hr=CoCreateGuid(&guid);if(FAILED(hr))return hr;wchar_t id[40];StringFromGUID2(guid,id,40);Work work;work.path=root+L"\\"+id;if(!CreateDirectoryW(work.path.c_str(),nullptr))return HRESULT_FROM_WIN32(GetLastError());
   std::wstring source=work.path+L"\\source"+extension,output=work.path+L"\\thumbnail.png";
   STATSTG stat={};hr=stream->Stat(&stat,STATFLAG_DEFAULT);if(FAILED(hr))return hr;
   bool original=false;
   // Real file streams normally supply their path. Reuse it for large videos instead of copying gigabytes.
   // Verify size and prefix against the stream and accept local drive paths only.
   if(stat.pwcsName){std::wstring candidate(stat.pwcsName);CoTaskMemFree(stat.pwcsName);if(candidate.size()>3&&candidate[1]==L':'&&candidate[2]==L'\\'){
    Handle probe;probe.h=CreateFileW(candidate.c_str(),GENERIC_READ,FILE_SHARE_READ|FILE_SHARE_WRITE|FILE_SHARE_DELETE,nullptr,OPEN_EXISTING,FILE_ATTRIBUTE_NORMAL,nullptr);
    LARGE_INTEGER length={};if(probe.h!=INVALID_HANDLE_VALUE&&GetFileSizeEx(probe.h,&length)&&length.QuadPart==static_cast<LONGLONG>(stat.cbSize.QuadPart)){
     BYTE fromFile[1024],fromStream[1024];DWORD count=0;ULONG read=0;LARGE_INTEGER zero={};
     if(SUCCEEDED(stream->Seek(zero,STREAM_SEEK_SET,nullptr))&&ReadFile(probe.h,fromFile,1024,&count,nullptr)&&SUCCEEDED(stream->Read(fromStream,1024,&read))&&count==read&&memcmp(fromFile,fromStream,count)==0){source=candidate;original=true;}
    }
   }}
   if(!original){
    if(stat.cbSize.QuadPart>64ull*1024*1024)return HRESULT_FROM_WIN32(ERROR_FILE_TOO_LARGE);
    Handle file;file.h=CreateFileW(source.c_str(),GENERIC_WRITE,0,nullptr,CREATE_NEW,FILE_ATTRIBUTE_TEMPORARY,nullptr);if(file.h==INVALID_HANDLE_VALUE)return HRESULT_FROM_WIN32(GetLastError());
    LARGE_INTEGER zero={};hr=stream->Seek(zero,STREAM_SEEK_SET,nullptr);if(FAILED(hr))return hr;
    std::vector<BYTE> buffer(131072);ULONGLONG total=0;ULONG got=0;
    do{hr=stream->Read(buffer.data(),static_cast<ULONG>(buffer.size()),&got);if(FAILED(hr))return hr;if(!got)break;total+=got;if(total>64ull*1024*1024)return HRESULT_FROM_WIN32(ERROR_FILE_TOO_LARGE);DWORD written=0;if(!WriteFile(file.h,buffer.data(),got,&written,nullptr)||written!=got)return E_FAIL;}while(got);
   }
   wchar_t location[32768];DWORD length=GetModuleFileNameW(moduleHandle,location,32768);if(!length||length>=32768)return E_FAIL;std::wstring app(location,length);app=app.substr(0,app.find_last_of(L"\\"))+L"\\RPMViewer.exe";
   std::wstring command=L"\""+app+L"\" --thumbnail \""+source+L"\" \""+output+L"\" "+std::to_wstring(edge);
   Handle job;job.h=CreateJobObjectW(nullptr,nullptr);if(!job.h)return E_FAIL;JOBOBJECT_EXTENDED_LIMIT_INFORMATION limits={};limits.BasicLimitInformation.LimitFlags=JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE|JOB_OBJECT_LIMIT_JOB_MEMORY;limits.JobMemoryLimit=768ull*1024*1024;if(!SetInformationJobObject(job.h,JobObjectExtendedLimitInformation,&limits,sizeof(limits)))return E_FAIL;
   STARTUPINFOW startup={};startup.cb=sizeof(startup);PROCESS_INFORMATION process={};
   if(!CreateProcessW(app.c_str(),command.data(),nullptr,nullptr,FALSE,CREATE_NO_WINDOW|CREATE_SUSPENDED,nullptr,nullptr,&startup,&process))return HRESULT_FROM_WIN32(GetLastError());
   Handle running;running.h=process.hProcess;Handle thread;thread.h=process.hThread;
   if(!AssignProcessToJobObject(job.h,running.h)){TerminateProcess(running.h,1);return E_FAIL;}ResumeThread(thread.h);
   DWORD wait=WaitForSingleObject(running.h,18000),exit=1;if(wait==WAIT_OBJECT_0)GetExitCodeProcess(running.h,&exit);else TerminateJobObject(job.h,1);
   TerminateJobObject(job.h,0);
   for(int i=0;i<100;i++){JOBOBJECT_BASIC_ACCOUNTING_INFORMATION accounting={};if(!QueryInformationJobObject(job.h,JobObjectBasicAccountingInformation,&accounting,sizeof(accounting),nullptr)||accounting.ActiveProcesses==0)break;Sleep(20);}
   CloseHandle(job.h);job.h=nullptr;
   if(wait!=WAIT_OBJECT_0||exit!=0)return E_FAIL;
   hr=Decode(output.c_str(),bitmap);if(SUCCEEDED(hr))*alpha=WTSAT_ARGB;return hr;
  }catch(const std::bad_alloc&){return E_OUTOFMEMORY;}catch(...){return E_FAIL;}
 }
};
class Factory final:public IClassFactory{
 LONG refs=1;const wchar_t* extension;
 public:explicit Factory(const wchar_t* ext):extension(ext){InterlockedIncrement(&objects);}~Factory(){InterlockedDecrement(&objects);}
 HRESULT STDMETHODCALLTYPE QueryInterface(REFIID iid,void** out)override{if(!out)return E_POINTER;*out=nullptr;if(iid!=IID_IUnknown&&iid!=IID_IClassFactory)return E_NOINTERFACE;*out=static_cast<IClassFactory*>(this);AddRef();return S_OK;}
 ULONG STDMETHODCALLTYPE AddRef()override{return InterlockedIncrement(&refs);}ULONG STDMETHODCALLTYPE Release()override{auto n=InterlockedDecrement(&refs);if(!n)delete this;return n;}
 HRESULT STDMETHODCALLTYPE CreateInstance(IUnknown* outer,REFIID iid,void** out)override{if(!out)return E_POINTER;*out=nullptr;if(outer)return CLASS_E_NOAGGREGATION;auto provider=new(std::nothrow)Provider(extension);if(!provider)return E_OUTOFMEMORY;auto hr=provider->QueryInterface(iid,out);provider->Release();return hr;}
 HRESULT STDMETHODCALLTYPE LockServer(BOOL lock)override{if(lock)InterlockedIncrement(&objects);else InterlockedDecrement(&objects);return S_OK;}
};
extern "C" __declspec(dllexport) HRESULT __stdcall DllGetClassObject(REFCLSID clsid,REFIID iid,void** out){if(!out)return E_POINTER;*out=nullptr;for(const auto& format:formats)if(IsEqualCLSID(clsid,ClassId(format.id))){auto factory=new(std::nothrow)Factory(format.extension);if(!factory)return E_OUTOFMEMORY;auto hr=factory->QueryInterface(iid,out);factory->Release();return hr;}return CLASS_E_CLASSNOTAVAILABLE;}
extern "C" __declspec(dllexport) HRESULT __stdcall DllCanUnloadNow(){return objects==0?S_OK:S_FALSE;}
BOOL WINAPI DllMain(HINSTANCE instance,DWORD reason,LPVOID){if(reason==DLL_PROCESS_ATTACH){moduleHandle=instance;DisableThreadLibraryCalls(instance);}return TRUE;}
