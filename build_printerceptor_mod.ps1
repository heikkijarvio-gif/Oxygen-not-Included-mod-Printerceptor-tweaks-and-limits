param([string]$GameDir = $env:ONI_GAME_DIR)

$ErrorActionPreference = 'Stop'
if (-not $GameDir) { throw 'Pass -GameDir or set ONI_GAME_DIR.' }
$managed = Join-Path $GameDir 'OxygenNotIncluded_Data\Managed'
$cache = Join-Path $env:TEMP 'printerceptor-build-dependencies'
New-Item -ItemType Directory -Force $cache | Out-Null

function Get-VerifiedPackage($Name, $Version, $Hash) {
    $archive = Join-Path $cache "$Name.$Version.zip"
    $folder = Join-Path $cache "$Name.$Version"
    if (-not (Test-Path -LiteralPath $archive)) {
        Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/$Name/$Version/$Name.$Version.nupkg" -OutFile $archive
    }
    if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $Hash) {
        throw "Package hash mismatch: $Name"
    }
    if (-not (Test-Path -LiteralPath $folder)) { Expand-Archive -LiteralPath $archive -DestinationPath $folder }
    return $folder
}

$plib = Get-VerifiedPackage 'plib' '4.26.0' 'EE91EAB3045DF5BD7C9F0C2614EFDCD5007874E5DCDFD829355328F5E14F9F9E'
$repack = Get-VerifiedPackage 'ilrepack' '2.0.48' '799017B829A6ED69FAC0D4FC0A874A4A6A9951F46D73A3CCE20BA016796B949F'
$plibDll = Join-Path $plib 'lib\net48\PLib.dll'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$references = @('Assembly-CSharp.dll', 'Assembly-CSharp-firstpass.dll', '0Harmony.dll',
    'netstandard.dll', 'UnityEngine.dll', 'UnityEngine.CoreModule.dll',
    'UnityEngine.UI.dll', 'UnityEngine.UIModule.dll', 'Unity.TextMeshPro.dll')
$arguments = @('/nologo', '/target:library', '/optimize+', "/out:$cache\PrinterceptorTweaks.dll",
    '/reference:System.Runtime.Serialization.dll', "/reference:$plibDll")
foreach ($reference in $references) {
    $file = Join-Path $managed $reference
    if (-not (Test-Path -LiteralPath $file)) { throw "Missing game assembly: $file" }
    $arguments += "/reference:$file"
}
$arguments += Get-ChildItem (Join-Path $PSScriptRoot 'src') -Filter '*.cs' | ForEach-Object FullName
& $compiler @arguments
if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $LASTEXITCODE" }
$buildDir = Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Force $buildDir | Out-Null
$output = Join-Path $buildDir 'PrinterceptorTweaks.dll'
& (Join-Path $repack 'tools\ILRepack.exe') /ndebug "/out:$output" "/lib:$managed" "/lib:$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319" "$cache\PrinterceptorTweaks.dll" $plibDll
if ($LASTEXITCODE -ne 0) { throw "Assembly merge failed: $LASTEXITCODE" }
$versionLine = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'mod\mod_info.yaml') |
    Where-Object { $_ -match '^version:\s*\S+' } | Select-Object -First 1
if (-not $versionLine) { throw 'Missing version in mod_info.yaml.' }
$version = ($versionLine -replace '^version:\s*', '').Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "Invalid mod version: $version" }
$modDir = Join-Path $PSScriptRoot 'mod'
$versioned = Join-Path $modDir ("PrinterceptorTweaks_v{0}.dll" -f $version)
Get-ChildItem -LiteralPath $modDir -Filter 'PrinterceptorTweaks_v*.dll' |
    Where-Object { $_.FullName -ne $versioned } | ForEach-Object {
        Move-Item -LiteralPath $_.FullName -Destination (Join-Path $buildDir ("previous_{0}_{1}" -f [guid]::NewGuid(), $_.Name))
    }
Copy-Item -LiteralPath $output -Destination $versioned -Force
Write-Output "Built $versioned"
