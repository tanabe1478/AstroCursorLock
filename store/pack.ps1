param([string]$Name,[string]$Publisher,[string]$PublisherDisplayName)
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot\.."
$tool=(Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.*\x64\makeappx.exe" | Sort-Object { [version]$_.Directory.Parent.Name } -Descending | Select-Object -First 1).FullName
if(!$tool){throw 'Windows SDK required'}
[xml]$xml=Get-Content store/AppxManifest.xml -Raw
$out='dist/preview.msix'
if($Name -or $Publisher -or $PublisherDisplayName){
 if(!$Name -or !$Publisher -or !$PublisherDisplayName){throw 'Supply all three values from Product identity'}
 $xml.Package.Identity.Name=$Name;$xml.Package.Identity.Publisher=$Publisher
 $xml.Package.Properties.PublisherDisplayName=$PublisherDisplayName
 $out='dist/AstroCursorLock.msix'
}
$stage=New-Item -ItemType Directory -Path (Join-Path ([IO.Path]::GetTempPath()) ([GUID]::NewGuid()))
try {
 $xml.Save("$stage\AppxManifest.xml")
 Copy-Item dist/AstroCursorLock.exe $stage
 New-Item -ItemType Directory "$stage\Assets" | Out-Null
 Copy-Item assets/orbit*.png "$stage\Assets"
 & $tool pack /o /d $stage.FullName /p $out
 if($LASTEXITCODE){throw 'MakeAppx failed'}
}finally{Remove-Item $stage.FullName -Recurse -Force}
