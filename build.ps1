param([switch]$ArtOnly,[switch]$Test,[switch]$Package)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
foreach($d in 'dist','build','assets') { New-Item -Force -ItemType Directory -Path $d | Out-Null }
$csc = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe'
if (!(Test-Path $csc)) { $csc = (Get-Command csc.exe).Source }
$fx = 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.7.1'
$flags = @('/nologo','/optimize+','/deterministic','/langversion:7.3','/codepage:65001','/noconfig','/nostdlib',"/lib:$fx",'/r:mscorlib.dll,System.dll,System.Core.dll,System.Xml.dll,System.Xaml.dll,System.Drawing.dll,System.Windows.Forms.dll,WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Runtime.Serialization.dll')
& $csc @flags /out:build\Art.exe art\*.cs tests\ArtPreview.cs
if ($LASTEXITCODE) { throw "Art compile failed" }
& .\build\Art.exe
if ($LASTEXITCODE) { throw "Art generation failed" }
if ($ArtOnly) { return }
& $csc @flags /target:winexe /win32icon:assets\Shiguang.ico /win32manifest:src\app.manifest /out:dist\Shiguang.exe src\*.cs art\*.cs
if ($LASTEXITCODE) { throw "Compile failed" }
if ($Test) {
    & $csc @flags /win32icon:assets\Shiguang.ico /win32manifest:src\app.manifest /out:build\Verify.exe /main:Shiguang.Verify src\*.cs art\*.cs tests\Verify.cs tests\Extras.cs tests\Matrix.cs tests\Harvest.cs tests\Clock15.cs tests\Weekly.cs tests\QuickAdd.cs tests\Transfer.cs tests\Features16.cs tests\Repeat17.cs tests\DaySheets.cs tests\Features17.cs
    if ($LASTEXITCODE) { throw "Test compile failed" }
    & .\build\Verify.exe
    if ($LASTEXITCODE) { throw "Test failed" }
    & $csc @flags /win32manifest:src\app.manifest /out:build\Smoke.exe tests\Smoke.cs
    if ($LASTEXITCODE) { throw "Smoke compile failed" }
    & .\build\Smoke.exe dist\Shiguang.exe
    if ($LASTEXITCODE) { throw "Smoke test failed" }
}
if ($Package) {
    & .\packaging\Build-Msi.ps1
}
