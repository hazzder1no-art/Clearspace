param([switch]$Test,[switch]$Checks,[string]$Repo="",[string]$Version="1.1.9")
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
if($Repo -and $Repo -cnotmatch '^[a-zA-Z0-9][a-zA-Z0-9-]*/[a-zA-Z0-9_.-]+\z'){throw "Invalid repository"}
if($Version -notmatch '^\d+\.\d+\.\d+\z'){throw "Invalid version"}
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$opts=@('/target:winexe','/out:Clearspace.exe')
if($Test){$opts=@('/target:exe','/define:TEST','/out:Test.exe')}
if($Checks){$opts=@('/target:exe','/main:Checks','/out:Checks.exe','checks.cs')}
@"
[assembly:System.Reflection.AssemblyVersion("$Version.0")]
static class Build {public static readonly string Repo="$Repo",Number="$Version";}
"@ | Set-Content -Encoding utf8 config.g.cs
& "$fx\csc.exe" /nologo /codepage:65001 /optimize+ /win32icon:app.ico /resource:ui.xaml,ui.xaml /r:System.Xaml.dll /r:System.Web.Extensions.dll /r:"$fx\WPF\WindowsBase.dll" /r:"$fx\WPF\PresentationFramework.dll" /r:"$fx\WPF\PresentationCore.dll" @opts app.cs cache.cs language.cs updates.cs config.g.cs
if($LASTEXITCODE){throw "Compilation failed"}







