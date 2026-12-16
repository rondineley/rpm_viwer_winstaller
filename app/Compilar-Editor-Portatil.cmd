@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
 echo Instale o SDK .NET 8 x64 oficial para compilar esta atualizacao.
 echo https://dotnet.microsoft.com/download/dotnet/8.0
 pause
 exit /b 1
)
dotnet run --project tests-editor/EditorChecks.csproj -c Release
if errorlevel 1 goto :failed
dotnet run --project tests/CoreChecks.csproj -c Release
if errorlevel 1 goto :failed
dotnet run --project tests-media/MediaChecks.csproj -c Release
if errorlevel 1 goto :failed
dotnet publish src/RPMViewer/RPMViewer.csproj -c Release -r win-x64 --self-contained true -o publish-editor -p:PublishSingleFile=false
if errorlevel 1 goto :failed
copy /y LICENSE publish-editor\LICENSE >nul
copy /y README.md publish-editor\README.md >nul
xcopy /e /i /y licenses publish-editor\licenses >nul
if errorlevel 1 goto :failed
xcopy /e /i /y docs publish-editor\docs >nul
if errorlevel 1 goto :failed
echo RPM Viewer portable mode>publish-editor\portable.flag
echo.
echo Compilacao concluida. Mantenha todos os arquivos em publish-editor.
echo Esta variante usa o Microsoft Edge WebView2 instalado no Windows.
echo Para Office, configure o LibreOffice pelo menu do programa.
explorer "%CD%\publish-editor"
pause
exit /b 0
:failed
echo.
echo Falha. Nao distribua a pasta de saida como se fosse uma compilacao concluida.
pause
exit /b 1
