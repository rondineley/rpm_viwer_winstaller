param([Parameter(Mandatory=$true)][string]$FullInstaller,[Parameter(Mandatory=$true)][string]$Launcher,[Parameter(Mandatory=$true)][string]$Destination)
$ErrorActionPreference='Stop'
$rpmSourcePath=[IO.Path]::GetFullPath($FullInstaller)
$rpmLauncherPath=[IO.Path]::GetFullPath($Launcher)
$rpmDirectory=[IO.Path]::GetFullPath($Destination)
New-Item -ItemType Directory -Force $rpmDirectory | Out-Null
$rpmFirstPath=Join-Path $rpmDirectory 'RPMViewer-0.9.7-Instalar.exe'
$rpmSecondPath=Join-Path $rpmDirectory 'RPMViewer-0.9.7-Dados.bin'
$rpmTotal=(Get-Item $rpmSourcePath).Length
$rpmStubLength=(Get-Item $rpmLauncherPath).Length
$rpmFirstLength=[Math]::Min([long](350MB),$rpmTotal-1)
$rpmSecondLength=$rpmTotal-$rpmFirstLength
$rpmHash=(Get-FileHash $rpmSourcePath -Algorithm SHA256).Hash
[byte[]]$rpmDigest=for($rpmIndex=0;$rpmIndex -lt 64;$rpmIndex+=2){[Convert]::ToByte($rpmHash.Substring($rpmIndex,2),16)}
$rpmSource=[IO.File]::OpenRead($rpmSourcePath)
$rpmStub=[IO.File]::OpenRead($rpmLauncherPath)
$rpmFirst=[IO.File]::Create($rpmFirstPath)
$rpmSecond=[IO.File]::Create($rpmSecondPath)
try {
 $rpmStub.CopyTo($rpmFirst)
 $rpmBuffer=New-Object byte[] (1MB)
 $rpmRemaining=$rpmFirstLength
 while($rpmRemaining -gt 0){$rpmCount=$rpmSource.Read($rpmBuffer,0,[int][Math]::Min($rpmBuffer.Length,$rpmRemaining));if($rpmCount -le 0){throw 'Pacote incompleto'};$rpmFirst.Write($rpmBuffer,0,$rpmCount);$rpmRemaining-=$rpmCount}
 $rpmSource.CopyTo($rpmSecond)
 $rpmWriter=[IO.BinaryWriter]::new($rpmFirst,[Text.Encoding]::UTF8,$true)
 $rpmWriter.Write([Text.Encoding]::ASCII.GetBytes('RPMSETUP'))
 $rpmWriter.Write([uint32]1)
 $rpmWriter.Write([uint64]$rpmStubLength)
 $rpmWriter.Write([uint64]$rpmFirstLength)
 $rpmWriter.Write([uint64]$rpmSecondLength)
 $rpmWriter.Write($rpmDigest)
 $rpmWriter.Flush();$rpmWriter.Dispose()
} finally {$rpmSource.Dispose();$rpmStub.Dispose();$rpmFirst.Dispose();$rpmSecond.Dispose()}
Write-Host $rpmFirstPath
Write-Host $rpmSecondPath
