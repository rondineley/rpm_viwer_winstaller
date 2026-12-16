#define NOMINMAX
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <shlobj.h>
#include <shlwapi.h>
#include <propsys.h>
#include <thumbcache.h>
#include <iostream>
#include <string>
struct Format {const wchar_t* extension;unsigned id;};static const Format formats[]={
#include "formats.inc"
};
static const IID ThumbnailInterface={0xe357fccd,0xa995,0x4576,{0xb0,0x1f,0x23,0x46,0x30,0x15,0x4e,0x96}};
using GetClass=HRESULT(__stdcall*)(REFCLSID,REFIID,void**);using CanUnload=HRESULT(__stdcall*)();
int wmain(int argc,wchar_t** argv){
 if(argc<3)return 2;HRESULT hr=CoInitializeEx(nullptr,COINIT_APARTMENTTHREADED);if(FAILED(hr))return 3;
 HMODULE dll=LoadLibraryExW(argv[1],nullptr,LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR|LOAD_LIBRARY_SEARCH_SYSTEM32);if(!dll)return 4;
 auto get=reinterpret_cast<GetClass>(GetProcAddress(dll,"DllGetClassObject"));auto unload=reinterpret_cast<CanUnload>(GetProcAddress(dll,"DllCanUnloadNow"));if(!get||!unload)return 5;
 int result=0;
 for(int i=2;i<argc;i++){
  const wchar_t* extension=wcsrchr(argv[i],L'.');unsigned id=0;for(auto f:formats)if(extension&&!_wcsicmp(f.extension,extension))id=f.id;
  if(!id){result=6;break;}CLSID clsid={0x8A75C100,0x7686,0x4A6C,{0xA1,0x86,0,0,0,0,static_cast<BYTE>(id>>8),static_cast<BYTE>(id)}};
  IClassFactory* factory=nullptr;IThumbnailProvider* provider=nullptr;IInitializeWithStream* initialize=nullptr;IStream* stream=nullptr;HBITMAP bitmap=nullptr;WTS_ALPHATYPE alpha=WTSAT_UNKNOWN;
  hr=get(clsid,IID_IClassFactory,reinterpret_cast<void**>(&factory));if(SUCCEEDED(hr))hr=factory->CreateInstance(nullptr,ThumbnailInterface,reinterpret_cast<void**>(&provider));
  if(SUCCEEDED(hr))hr=provider->QueryInterface(IID_PPV_ARGS(&initialize));if(SUCCEEDED(hr))hr=SHCreateStreamOnFileEx(argv[i],STGM_READ|STGM_SHARE_DENY_NONE,0,FALSE,nullptr,&stream);
  if(SUCCEEDED(hr))hr=initialize->Initialize(stream,STGM_READ);
  if(SUCCEEDED(hr)&&initialize->Initialize(stream,STGM_READ)!=HRESULT_FROM_WIN32(ERROR_ALREADY_INITIALIZED))hr=E_FAIL;
  if(SUCCEEDED(hr)&&provider->GetThumbnail(0,&bitmap,&alpha)!=E_INVALIDARG)hr=E_FAIL;
  if(SUCCEEDED(hr))hr=provider->GetThumbnail(192,&bitmap,&alpha);
  BITMAP info={};if(SUCCEEDED(hr)&&(!bitmap||!GetObjectW(bitmap,sizeof(info),&info)||info.bmWidth<1||info.bmWidth>192||info.bmHeight<1||info.bmHeight>192||alpha!=WTSAT_ARGB))hr=E_FAIL;
  if(bitmap)DeleteObject(bitmap);if(stream)stream->Release();if(initialize)initialize->Release();if(provider)provider->Release();if(factory)factory->Release();
  if(FAILED(hr)){std::wcerr<<L"FAIL "<<argv[i]<<L" HRESULT=0x"<<std::hex<<static_cast<unsigned long>(hr)<<L"\n";result=7;break;}
  std::wcout<<L"OK thumbnail: "<<argv[i]<<L" ("<<info.bmWidth<<L"x"<<info.bmHeight<<L")\n";
 }
 if(unload()!=S_OK)result=8;FreeLibrary(dll);CoUninitialize();return result;
}
