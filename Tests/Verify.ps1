param([string]$Editor="$env:ProgramFiles\Unity\Hub\Editor\6000.3.9f1\Editor")
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot\..").Path
$rt="$root\Assets\Kiyi34\Runtime"
$ed="$root\Assets\Kiyi34\Editor"
$u="$Editor\Data"
$mono="$u\MonoBleedingEdge\lib\mono\4.8-api"
$out=(New-Item -Path "$root\Builds\Checks" -ItemType Directory -Force).FullName
if(!(Test-Path "$u\DotNetSdkRoslyn\csc.dll")){throw 'Unity 6 editor not found. Pass the Editor directory with -Editor.'}
function Invoke-Compiler($options){
    $options | Set-Content "$out\compile.rsp" -Encoding UTF8
    & "$u\NetCoreRuntime\dotnet.exe" "$u\DotNetSdkRoslyn\csc.dll" "@$out\compile.rsp"
    if($LASTEXITCODE -ne 0){throw 'C# compilation failed'}
}
function Get-AssemblyRefs($files){
    foreach($file in $files){'/reference:"'+$file.FullName+'"'}
}
$base=@('/nologo','/langversion:9','/nostdlib','/utf8output','/warn:4','/optimize+')
$net=$base+@("/reference:`"$u\NetStandard\ref\2.1.0\netstandard.dll`"")
$net+=Get-AssemblyRefs (Get-ChildItem "$u\NetStandard\compat\2.1.0" -Filter '*.dll' -Recurse)
$engine=Get-AssemblyRefs (Get-ChildItem "$u\Managed\UnityEngine" -Filter 'UnityEngine*.dll')
$editorRefs=Get-AssemblyRefs (Get-ChildItem "$u\Managed\UnityEngine" -Filter 'UnityEditor*.dll')
Invoke-Compiler ($net+$engine+@('/t:library',"/out:`"$out\Kiyi.dll`"","`"$rt\*.cs`""))
Invoke-Compiler ($net+$engine+$editorRefs+@('/t:library','/define:UNITY_EDITOR',"/out:`"$out\EditorRuntime.dll`"","`"$rt\*.cs`""))
Invoke-Compiler ($net+$engine+$editorRefs+@('/t:library','/define:UNITY_EDITOR',"/reference:`"$out\EditorRuntime.dll`"","/out:`"$out\KiyiEditor.dll`"","`"$ed\*.cs`""))
$framework=$base+@("/reference:`"$mono\mscorlib.dll`"","/reference:`"$mono\System.dll`"","/reference:`"$mono\System.Core.dll`"","/reference:`"$mono\Facades\netstandard.dll`"")
Invoke-Compiler ($framework+@('/t:exe',"/out:`"$out\Smoke.exe`"","`"$rt\Sim*.cs`"","`"$rt\FrameSample.cs`"","`"$PSScriptRoot\Run.cs`"","`"$PSScriptRoot\Pilot.cs`""))
& "$u\MonoBleedingEdge\bin\mono.exe" "$out\Smoke.exe"
if($LASTEXITCODE -ne 0){throw 'Simulation tests failed'}
Invoke-Compiler ($framework+$engine+@('/t:exe',"/out:`"$out\Models.exe`"","/reference:`"$out\Kiyi.dll`"","`"$PSScriptRoot\Models.cs`""))
$prev=$env:MONO_PATH
try{
    $env:MONO_PATH="$u\Managed\UnityEngine;$u\Managed"
    & "$u\MonoBleedingEdge\bin\mono.exe" "$out\Models.exe"
    if($LASTEXITCODE -ne 0){throw 'Mesh tests failed'}
}finally{$env:MONO_PATH=$prev}
