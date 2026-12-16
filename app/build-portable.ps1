param([string]$RuntimeFolder = "$PSScriptRoot\dependencies\WebView2Runtime")
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if (-not (Test-Path (Join-Path $RuntimeFolder 'msedgewebview2.exe'))) { throw 'Indique uma pasta de WebView2 Fixed Version x64 extraída, contendo msedgewebview2.exe.' }
foreach($component in @('msedgewebview2.exe','msedge.dll')) {
 $signature=Get-AuthenticodeSignature (Join-Path $RuntimeFolder $component)
 if($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'Microsoft'){throw "Componente sem assinatura Microsoft valida: $component"}
}
$stage=Join-Path $PSScriptRoot 'portable-stage\RPMViewer-Portable'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
dotnet publish src/RPMViewer/RPMViewer.csproj -c Release -r win-x64 --self-contained true -o $stage -p:PublishSingleFile=false
if ($LASTEXITCODE) { throw 'Falha na publicação' }
Copy-Item $RuntimeFolder (Join-Path $stage 'WebView2Runtime') -Recurse
Copy-Item @('LICENSE','README.md','LEIA-ME-PORTATIL.txt') $stage
Copy-Item @('docs','licenses') $stage -Recurse
Set-Content (Join-Path $stage 'portable.flag') 'RPM Viewer portable mode' -Encoding ASCII
New-Item -ItemType Directory -Force dist | Out-Null
dotnet run --project tests/CoreChecks.csproj -c Release -- --validate-pe $stage
if($LASTEXITCODE){throw 'O pacote possui componentes PE incompletos. Nao sera compactado.'}
$zip=Join-Path $PSScriptRoot 'dist\RPMViewer-0.9.7-Portable-Windows-x64.zip'
if(Test-Path $zip){Remove-Item $zip}
Compress-Archive -Path $stage -DestinationPath $zip -CompressionLevel Optimal
Write-Host $zip
