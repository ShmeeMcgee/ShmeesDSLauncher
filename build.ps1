param([switch]$IncludeEmulator)
$ErrorActionPreference = 'Stop'
$projectRoot = $PSScriptRoot
$buildDir = Join-Path $projectRoot 'dist'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
New-Item -ItemType Directory -Path $buildDir -Force | Out-Null
$target = Join-Path $buildDir 'Shmees DS Launcher.exe'
$icon = Join-Path $projectRoot 'assets\DSLauncherLogo.ico'
$logo = Join-Path $projectRoot 'assets\DSLauncherLogo.png'
& $compiler /nologo /target:winexe /optimize+ "/win32icon:$icon" "/resource:$logo,ShmeesLogo" "/out:$target" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll /reference:Microsoft.CSharp.dll (Join-Path $projectRoot 'src\DSLibrary.cs') (Join-Path $projectRoot 'src\CoverTile.cs') (Join-Path $projectRoot 'src\InstallForm.cs')
if ($LASTEXITCODE -ne 0) { throw 'C# build failed.' }
Copy-Item -LiteralPath $target -Destination (Join-Path $buildDir 'Install Shmees DS Launcher.exe')
$assetDir = Join-Path $buildDir 'Windows\DSLibrary'
New-Item -ItemType Directory -Path (Join-Path $assetDir 'covers'),(Join-Path $buildDir 'Games\ROMs\NintendoDS') -Force | Out-Null
Copy-Item -LiteralPath $icon,$logo -Destination $assetDir
if ($IncludeEmulator) {
    $archive = Join-Path $buildDir 'melonDS-download.zip'
    Invoke-WebRequest 'https://github.com/melonDS-emu/melonDS/releases/download/1.1/melonDS-1.1-windows-x86_64.zip' -OutFile $archive
    if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne '9F3F8A244103BE20B5B657AF5B0ED1B2A66BB20A7181476A6D294C9A53D4F8C8') { throw 'melonDS release checksum mismatch.' }
    $emuDir = Join-Path $buildDir 'Windows\melonDS'
    Expand-Archive -LiteralPath $archive -DestinationPath $emuDir -Force
    foreach ($name in 'saves','states','cheats') { New-Item -ItemType Directory -Path (Join-Path $emuDir "portable\$name") -Force | Out-Null }
    $config = Join-Path $emuDir 'portable\melonDS.toml'
    if (!(Test-Path -LiteralPath $config)) { Copy-Item -LiteralPath (Join-Path $projectRoot 'assets\melonDS.toml') -Destination $config }
    Invoke-WebRequest 'https://raw.githubusercontent.com/melonDS-emu/melonDS/1.1/LICENSE' -OutFile (Join-Path $emuDir 'LICENSE')
    Set-Content -LiteralPath (Join-Path $emuDir 'SOURCE.txt') -Value 'Official melonDS 1.1 source: https://github.com/melonDS-emu/melonDS/tree/1.1'
    Remove-Item -LiteralPath $archive
}
Write-Output "Built $target"
