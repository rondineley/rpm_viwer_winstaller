$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Instale o SDK .NET 8 x64 para compilar. O usuário final não precisa do SDK.' }
dotnet restore src/RPMViewer/RPMViewer.csproj
if ($LASTEXITCODE) { throw 'Falha na restauração NuGet' }
dotnet run --project tests/CoreChecks.csproj -c Release
if ($LASTEXITCODE) { throw 'Testes falharam' }
dotnet run --project tests-media/MediaChecks.csproj -c Release
if ($LASTEXITCODE) { throw 'Testes de WebP e links falharam' }
dotnet run --project tests-offline/OfflineChecks.csproj -c Release
if ($LASTEXITCODE) { throw 'Testes do editor offline falharam' }
dotnet publish src/RPMViewer/RPMViewer.csproj -c Release -r win-x64 --self-contained true -o publish -p:PublishSingleFile=false
if ($LASTEXITCODE) { throw 'Falha na publicação' }
& ./shell/build.ps1 -OutputDirectory (Join-Path $PSScriptRoot 'publish') -RunSmokeTests
dotnet run --project tests/CoreChecks.csproj -c Release -- --validate-pe publish
if ($LASTEXITCODE) { throw 'Componentes PE incompletos. Publicacao interrompida.' }
$nsis = Get-Command makensis -ErrorAction SilentlyContinue
if (-not $nsis) {
 $candidate = Join-Path ${env:ProgramFiles(x86)} 'NSIS\makensis.exe'
 if (Test-Path $candidate) { $nsis = $candidate } else { throw 'Instale NSIS 3 ou adicione makensis ao PATH. A pasta publish já contém a aplicação.' }
}
$runtime = 'installer/dependencies/MicrosoftEdgeWebView2RuntimeInstallerX64.exe'
if (-not (Test-Path $runtime)) { throw 'Baixe o Evergreen Standalone x64 do WebView2 oficial para installer/dependencies. Consulte docs/COMPILACAO.md.' }
$signature = Get-AuthenticodeSignature $runtime
if ($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'Microsoft') { throw 'O instalador WebView2 precisa de assinatura Microsoft válida.' }
$entries = [System.Collections.Generic.List[string]]::new()
$directories = [System.Collections.Generic.HashSet[string]]::new()
foreach ($base in @('publish','docs','licenses')) {
 foreach ($file in Get-ChildItem $base -Recurse -File) {
  $relative = $file.FullName.Substring((Resolve-Path $base).Path.Length + 1)
  if ($base -ne 'publish') { $relative = "$base\$relative" }
  $entries.Add('Delete "$INSTDIR\' + $relative + '"')
  $parent = Split-Path $relative -Parent
  while ($parent) { [void]$directories.Add($parent); $parent = Split-Path $parent -Parent }
 }
}
foreach ($file in @('rpm.ico','LICENSE','README.md')) { $entries.Add('Delete "$INSTDIR\' + $file + '"') }
foreach ($dir in ($directories | Sort-Object Length -Descending)) { $entries.Add('RMDir "$INSTDIR\' + $dir + '"') }
$entries | Set-Content installer/uninstall-files.nsh -Encoding UTF8
New-Item -ItemType Directory -Force dist | Out-Null
& $nsis installer/RPMViewer.nsi
if ($LASTEXITCODE) { throw 'Falha ao criar instalador' }
Write-Host 'Instalador unico gerado em dist/RPMViewer-0.10.15-Setup-x64.exe.'

& $nsis installer/RPMViewer.Update.nsi
if ($LASTEXITCODE) { throw 'Falha ao gerar atualizacao pequena' }
