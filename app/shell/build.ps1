param([Parameter(Mandatory=$true)][string]$OutputDirectory,[switch]$RunSmokeTests)
$ErrorActionPreference='Stop'
$destination=[IO.Path]::GetFullPath($OutputDirectory)
if(-not(Get-Command cmake -ErrorAction SilentlyContinue)){throw 'Para compilar a extensao do Explorador, instale CMake e Visual Studio 2022 Build Tools com Desktop development with C++ e Windows SDK. O usuario final nao precisa dessas ferramentas.'}
cmake -S $PSScriptRoot -B "$PSScriptRoot/build" -A x64
if($LASTEXITCODE){throw 'Falha ao configurar o compilador C++ x64'}
cmake --build "$PSScriptRoot/build" --config Release
if($LASTEXITCODE){throw 'Falha na extensao de miniaturas'}
New-Item -ItemType Directory -Force $destination | Out-Null
Copy-Item "$PSScriptRoot/build/Release/RPMThumbnail.dll" $destination -Force
if($RunSmokeTests){
 $repository=Split-Path $PSScriptRoot -Parent
 & "$PSScriptRoot/build/Release/RPMThumbnailSmoke.exe" "$destination/RPMThumbnail.dll" "$repository/tests-media/fixtures/transparência.webp" "$repository/tests-media/fixtures/animado.webp" "$repository/tests-native/fixtures/Prévia de texto.txt" "$repository/tests-native/fixtures/codigo.html" "$repository/tests-native/fixtures/primeira-pagina.pdf"
 if($LASTEXITCODE){throw 'Teste nativo de miniaturas falhou; instalador interrompido'}
}
