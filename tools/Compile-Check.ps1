param(
    [string]$UnityEditor = 'C:\Program Files\Unity\Hub\Editor\6000.5.9f1\Editor',
    [string]$Output = (Join-Path $env:TEMP 'touhou-compile-check.dll')
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$mono = Join-Path $UnityEditor 'Data\MonoBleedingEdge\bin\mono.exe'
$csc = Join-Path $UnityEditor 'Data\MonoBleedingEdge\lib\mono\4.5\csc.exe'
$managed = Join-Path $UnityEditor 'Data\Managed\UnityEngine'
$shim = Join-Path $UnityEditor 'Data\NetStandard\compat\2.1.0\shims\netfx'
$netstandard = Join-Path $UnityEditor 'Data\NetStandard\ref\2.1.0\netstandard.dll'

foreach ($path in @($mono, $csc, $managed, $shim, $netstandard)) {
    if (-not (Test-Path $path)) { throw "Unity compile dependency missing: $path" }
}

# The editor's Mono csc defaults to the 4.5 profile. Unity's UGUI/TMP template
# assemblies are built against netstandard 2.1, so compile against the netfx
# shims plus the netstandard reference instead of the default profile.
$refs = @(
    ('-r:' + $netstandard),
    ('-r:' + (Join-Path $shim 'mscorlib.dll')),
    ('-r:' + (Join-Path $shim 'System.dll')),
    ('-r:' + (Join-Path $shim 'System.Core.dll')),
    ('-r:' + (Join-Path $managed 'Unity.Scripting.dll'))
)
$refs += Get-ChildItem $managed -Filter 'UnityEngine*.dll' | ForEach-Object { '-r:' + $_.FullName }

$templateRoot = Join-Path $UnityEditor 'Data\Resources\PackageManager\ProjectTemplates\libcache'
$ui = Get-ChildItem $templateRoot -Recurse -Filter 'UnityEngine.UI.dll' | Select-Object -First 1
$tmp = Get-ChildItem $templateRoot -Recurse -Filter 'Unity.TextMeshPro.dll' | Select-Object -First 1
if (-not $ui -or -not $tmp) { throw 'UGUI/TextMeshPro template assemblies not found under ProjectTemplates/libcache' }
$refs += ('-r:' + $ui.FullName)
$refs += ('-r:' + $tmp.FullName)

$sources = Get-ChildItem (Join-Path $repo 'Assets\Scripts') -Recurse -Filter '*.cs' | ForEach-Object { $_.FullName }
if ($sources.Count -eq 0) { throw 'No C# sources under Assets/Scripts' }

Push-Location $repo
try {
    $args = @(
        $csc, '-nologo', '-nostdlib+', '-target:library', '-langversion:latest',
        '-unsafe', '-nowarn:0618', ('-out:' + $Output)
    ) + $refs + $sources
    & $mono @args
    $exit = $LASTEXITCODE
    if ($exit -ne 0) { throw "csc failed with exit code $exit" }
    $item = Get-Item $Output
    Write-Output ("COMPILE PASS: {0} C# files -> {1} ({2} bytes)" -f $sources.Count, $item.FullName, $item.Length)
}
finally {
    Pop-Location
}
