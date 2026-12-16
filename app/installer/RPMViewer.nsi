Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
!include "LogicLib.nsh"
!include "associations.nsh"
!include "thumbnails.nsh"
Name "RPM Viewer 0.10.15"
OutFile "../dist/RPMViewer-0.10.15-Setup-x64.exe"
InstallDir "$LOCALAPPDATA\Programs\RPMViewer"
RequestExecutionLevel user
SetCompressor zlib
Icon "../assets/rpm.ico"
UninstallIcon "../assets/rpm.ico"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TEXT "RPM Viewer com editores básicos offline para DOCX, XLSX e PPTX. Não instala nem depende do LibreOffice. Edição experimental, layout aproximado e fórmulas sem recálculo. O WebView2 offline está incluído para configuração automática quando ausente. Não é necessária internet para instalação e uso básico. Feche o RPM Viewer antes de continuar."
!define MUI_FINISHPAGE_RUN "$INSTDIR\RPMViewer.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Abrir RPM Viewer"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "Bundle-LICENSE.txt"
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "PortugueseBR"
Function .onInit
 ${IfNot} ${RunningX64}
  MessageBox MB_ICONSTOP "O RPM Viewer requer Windows x64."
  Abort
 ${EndIf}
FunctionEnd
Section "RPM Viewer" SEC01
 SetShellVarContext current
 Delete "$INSTDIR\Components\LibreOffice_26.2.6_Win_x86-64.msi"
 RMDir "$INSTDIR\Components"
 SetOutPath "$INSTDIR"
 File /r /x "RPMThumbnail.dll" /x "*.pdb" "../publish/*"
 ; This provider is unchanged from 0.9.5. Preserve an identical/newer mapped Shell DLL.
 SetOverwrite ifnewer
 File "../publish/RPMThumbnail.dll"
 SetOverwrite on
 File "../assets/rpm.ico"
 File "../LICENSE"
 File "../README.md"
 SetOutPath "$INSTDIR\docs"
 File /r "../docs/*"
 SetOutPath "$INSTDIR\licenses"
 File /r "../licenses/*"
 InitPluginsDir
 SetOutPath "$PLUGINSDIR"
 SetCompress off
 File "dependencies/MicrosoftEdgeWebView2RuntimeInstallerX64.exe"
 SetCompress auto
 webview_retry:
 DetailPrint "Verificando Microsoft Edge WebView2 Runtime…"
 ClearErrors
 ExecWait '"$INSTDIR\RPMViewer.exe" --webview-ready' $0
 IfErrors webview_install
 ${If} $0 == 0
  Goto webview_ready
 ${EndIf}
 webview_install:
 DetailPrint "Configurando WebView2 incluído, sem download…"
 ClearErrors
 ExecWait '"$PLUGINSDIR\MicrosoftEdgeWebView2RuntimeInstallerX64.exe" /silent /install' $0
 IfErrors webview_failed
 ; Verify actual availability, including when setup reports already installed.
 ExecWait '"$INSTDIR\RPMViewer.exe" --webview-ready' $1
 IfErrors webview_failed
 ${If} $1 == 0
  Goto webview_ready
 ${EndIf}
 webview_failed:
 MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Não foi possível preparar o WebView2 (código $0). Aguarde outras instalações terminarem e autorize a configuração quando o Windows solicitar. A instalação ainda não está completa." IDRETRY webview_retry
 Abort "A configuração do WebView2 não terminou."
 webview_ready:
 !insertmacro RPMRegister
 !insertmacro RPMRegisterThumbnails
 CreateDirectory "$SMPROGRAMS\RPM Viewer"
 CreateShortcut "$SMPROGRAMS\RPM Viewer\RPM Viewer.lnk" "$INSTDIR\RPMViewer.exe" "" "$INSTDIR\rpm.ico"
 CreateShortcut "$DESKTOP\RPM Viewer.lnk" "$INSTDIR\RPMViewer.exe" "" "$INSTDIR\rpm.ico"
 WriteUninstaller "$INSTDIR\Uninstall.exe"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer" "DisplayName" "RPM Viewer"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer" "DisplayVersion" "0.10.15"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer" "UninstallString" '"$INSTDIR\Uninstall.exe"'
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer" "DisplayIcon" "$INSTDIR\rpm.ico"
 WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer" "NoModify" 1
 WriteRegDWORD HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer" "NoRepair" 1
SectionEnd
Section "Uninstall"
 SetShellVarContext current
 !insertmacro RPMUnregisterThumbnails
 !insertmacro RPMUnregister
 Delete "$DESKTOP\RPM Viewer.lnk"
 RMDir /r "$SMPROGRAMS\RPM Viewer"
 Delete "$INSTDIR\Components\LibreOffice_26.2.6_Win_x86-64.msi"
 RMDir "$INSTDIR\Components"
 !include "uninstall-files.nsh"
 Delete /REBOOTOK "$INSTDIR\RPMThumbnail.dll"
 Delete "$INSTDIR\Uninstall.exe"
 RMDir "$INSTDIR"
 DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer"
 ; Deliberately retain preferences and never touch indexed folders or originals.
SectionEnd
