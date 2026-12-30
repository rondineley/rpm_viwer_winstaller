Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
!include "LogicLib.nsh"
!include "StrFunc.nsh"
${StrStr}
!include "associations.nsh"
!include "thumbnails.nsh"
Name "RPM Viewer 0.10.38 · Atualização"
OutFile "../dist/RPMViewer-0.10.38-Atualizar-x64.exe"
InstallDir "$LOCALAPPDATA\Programs\RPMViewer"
RequestExecutionLevel user
SetCompressor /SOLID lzma
Icon "../assets/rpm.ico"
UninstallIcon "../assets/rpm.ico"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TEXT "Esta atualização exige RPM Viewer 0.10.0, 0.10.1, 0.10.2, 0.10.3, 0.10.4, 0.10.5, 0.10.6, 0.10.7, 0.10.8, 0.10.9, 0.10.10, 0.10.11, 0.10.12, 0.10.13, 0.10.14, 0.10.15, 0.10.16, 0.10.17, 0.10.18, 0.10.19, 0.10.20, 0.10.21, 0.10.22, 0.10.23, 0.10.24, 0.10.25, 0.10.26, 0.10.27, 0.10.28, 0.10.29, 0.10.30, 0.10.31, 0.10.32, 0.10.33 0.10.34 0.10.35 0.10.36 ou 0.10.37 já instalado. Janela sempre maximizada por padrão, sem botão de restaurar, com opção no menu para desativar e preferência salva. Feche o RPM Viewer antes de continuar. Se instalou em outra pasta, selecione a pasta existente. Não baixa dependências e não modifica seus documentos ou preferências."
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
Function VerifyBase
 IfFileExists "$INSTDIR\RPMViewer.exe" 0 base_missing
 IfFileExists "$INSTDIR\coreclr.dll" 0 base_missing
 IfFileExists "$INSTDIR\libvlc\win-x64\libvlc.dll" 0 base_missing
 ClearErrors
 FileOpen $R0 "$INSTDIR\RPMViewer.deps.json" r
 IfErrors base_missing
 StrCpy $R3 0
 base_read:
 ClearErrors
 FileRead $R0 $R1
 IfErrors base_end
 IntOp $R3 $R3 + 1
 IntCmp $R3 6000 base_end base_test base_end
 base_test:
 ${StrStr} $R2 $R1 "RPMViewer/0.10.0"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.1"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.2"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.3"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.4"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.5"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.6"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.7"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.8"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.9"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.10"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.11"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.12"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.13"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.14"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.15"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.16"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.17"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.18"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.19"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.20"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.21"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.22"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.23"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.24"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.25"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.26"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.27"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.28"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.29"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.30"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.31"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.32"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.33"
 StrCmp $R2 "" 0 base_ok
 ${StrStr} $R2 $R1 "RPMViewer/0.10.34"
 StrCmp $R2 "" base_read base_ok
 base_ok:
 FileClose $R0
 Return
 base_end:
 FileClose $R0
 base_missing:
 MessageBox MB_ICONEXCLAMATION "Não foi localizada uma instalação completa do RPM Viewer 0.10.0/0.10.1/0.10.2/0.10.3/0.10.4/0.10.5/0.10.6/0.10.7/0.10.8/0.10.9/0.10.10/0.10.11/0.10.12/0.10.13/0.10.14/0.10.15/0.10.16/0.10.17/0.10.18/0.10.19/0.10.20/0.10.21/0.10.22/0.10.23/0.10.24/0.10.25/0.10.26/0.10.27/0.10.28/0.10.29/0.10.30/0.10.31/0.10.32/0.10.33/0.10.34 nesta pasta. Selecione a pasta em que instalou o aplicativo ou use o instalador completo. Nenhum arquivo foi atualizado."
 Abort
FunctionEnd
Section "RPM Viewer" SEC01
 Call VerifyBase
 SetShellVarContext current
 Delete "$INSTDIR\Components\LibreOffice_26.2.6_Win_x86-64.msi"
 RMDir "$INSTDIR\Components"
 SetOutPath "$INSTDIR"
 File "../publish/RPMViewer.exe"
 File "../publish/RPMViewer.dll"
 File "../publish/RPMViewer.deps.json"
 File "../publish/RPMViewer.runtimeconfig.json"
 File "../publish/WinRT.Runtime.dll"
 File "../publish/Microsoft.Windows.SDK.NET.dll"
 File "../assets/rpm.ico"
 File "../LICENSE"
 File "../README.md"
 SetOutPath "$INSTDIR\docs"
 File /r "../docs/*"
 SetOutPath "$INSTDIR\licenses"
 File /r "../licenses/*"
 !insertmacro RPMRegister
 !insertmacro RPMRegisterThumbnails
 CreateDirectory "$SMPROGRAMS\RPM Viewer"
 CreateShortcut "$SMPROGRAMS\RPM Viewer\RPM Viewer.lnk" "$INSTDIR\RPMViewer.exe" "" "$INSTDIR\rpm.ico"
 CreateShortcut "$DESKTOP\RPM Viewer.lnk" "$INSTDIR\RPMViewer.exe" "" "$INSTDIR\rpm.ico"
 WriteUninstaller "$INSTDIR\Uninstall.exe"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer" "DisplayName" "RPM Viewer"
 WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\RPMViewer" "DisplayVersion" "0.10.38"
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
