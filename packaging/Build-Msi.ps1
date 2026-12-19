[CmdletBinding()]
param(
    [string]$Exe,
    [string]$Icon,
    [string]$Output
)
$ErrorActionPreference = 'Stop'
if (-not $Exe) { $Exe = Join-Path $PSScriptRoot '..\dist\Shiguang.exe' }
if (-not $Icon) { $Icon = Join-Path $PSScriptRoot '..\assets\Shiguang.ico' }
$publishLatest = -not $Output
if ($publishLatest) {
    $info = (Get-Item -LiteralPath $Exe).VersionInfo
    $release = '{0}.{1}.{2}' -f $info.FileMajorPart,$info.FileMinorPart,$info.FileBuildPart
    $Output = Join-Path $PSScriptRoot "..\dist\Shiguang-Setup-$release.msi"
}
$exePath = (Get-Item -LiteralPath $Exe).FullName
$iconPath = (Get-Item -LiteralPath $Icon).FullName
$msiPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
if ([IO.Path]::GetExtension($msiPath) -ne '.msi') { throw 'Output must be an MSI file.' }
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}

$stage = Join-Path $PSScriptRoot ('tmp-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($stage)
try {
    Push-Location -LiteralPath $stage
    try {
        Copy-Item -LiteralPath $exePath -Destination 'Shiguang.exe'
        Copy-Item -LiteralPath $iconPath -Destination 'Shiguang.ico'
        & $csc /nologo /codepage:65001 /optimize+ /warnaserror+ /out:BuildMsi.exe ..\BuildMsi.cs
        if ($LASTEXITCODE) { throw 'Compilation of the MSI builder failed.' }
        & "$env:WINDIR\System32\makecab.exe" /D CompressionType=MSZIP Shiguang.exe Shiguang.cab | Out-Null
        if ($LASTEXITCODE) { throw 'Building the cabinet failed.' }
        & .\BuildMsi.exe build
        if ($LASTEXITCODE) { throw 'MSI build failed.' }
        # Open an independent, non-installing session for readback and file costing.
        & .\BuildMsi.exe verify
        if ($LASTEXITCODE) { throw 'MSI verification failed.' }
        New-Item -ItemType Directory -Path 'verify' | Out-Null
        & "$env:WINDIR\System32\expand.exe" -R payload.cab verify | Out-Null
        if ($LASTEXITCODE) { throw 'Extracting the embedded cabinet failed.' }
        if ((Get-FileHash -LiteralPath 'verify\Shiguang.exe').Hash -ne (Get-FileHash -LiteralPath $exePath).Hash) {
            throw 'Packaged EXE is different from the source.'
        }
        [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($msiPath))
        Copy-Item -LiteralPath 'Shiguang-Setup.msi' -Destination $msiPath -Force
        if ($publishLatest) {
            Copy-Item -LiteralPath $msiPath -Destination (Join-Path $PSScriptRoot '..\dist\Shiguang-Setup.msi') -Force
        }
        Write-Host "Verified MSI: $msiPath"
    } finally {
        Pop-Location
    }
} finally {
    $generated = Get-Item -LiteralPath $stage
    if ($generated.Parent.FullName -eq $PSScriptRoot -and $generated.Name -match '^tmp-[0-9a-f]{32}$') {
        Remove-Item -LiteralPath $generated.FullName -Recurse -Force
    }
}
