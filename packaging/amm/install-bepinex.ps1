<#
.SYNOPSIS
    Accessibility Mod Manager pre-install step for CultAccess: install the Cult of the Lamb
    BepInEx pack when the game does not already have it.

.DESCRIPTION
    CultAccess needs BepInExPack_CultOfTheLamb, not the generic BepInEx. The generic pack starts
    plugins from UnityEngine.CoreModule before Unity's player loop exists, so CultAccess loads,
    announces itself and is then mute; the game's own pack starts them from Assembly-CSharp. The
    manager's built-in BepInEx install cannot be used because that pack nests its files one
    folder down inside its zip.

    The same rules as packaging\installer\install-core.ps1, with the download pinned:
      - BepInEx already correct (core, winhttp.dll, doorstop_config.ini, and a BepInEx.cfg whose
        entrypoint targets Assembly-CSharp.dll): change nothing.
      - Otherwise download version 5.4.2101 from Thunderstore, refuse it unless its SHA-256
        matches, move the old core and root files aside, copy the pack in, verify, and put the
        old files back if anything fails. BepInEx\plugins and other mods are left alone.

    Runs from the game folder (runFromGameFolder). Exit 0 on success, 1 on failure, with the
    reason written to standard output.
#>
$ErrorActionPreference = 'Stop'

$packUrl = 'https://ccdn.thunderstore.io/live/repository/packages/BepInEx-BepInExPack_CultOfTheLamb-5.4.2101.zip'
$packHash = '99856440548C62B0C253AEE25DA220595AC01B902EE8C94132930049D967B609'
$gameDir = (Get-Location).Path

function Test-BepInExCorrect([string] $dir) {
    if (-not (Test-Path (Join-Path $dir 'BepInEx\core\BepInEx.Preloader.dll'))) { return $false }
    if (-not (Test-Path (Join-Path $dir 'winhttp.dll'))) { return $false }
    if (-not (Test-Path (Join-Path $dir 'doorstop_config.ini'))) { return $false }
    $config = Join-Path $dir 'BepInEx\config\BepInEx.cfg'
    if (-not (Test-Path $config)) { return $false }
    foreach ($line in Get-Content $config) {
        if ($line -match '^\s*Assembly\s*=\s*(.+?)\s*$') { return $matches[1] -ieq 'Assembly-CSharp.dll' }
    }
    return $false
}

try {
    if (-not (Test-Path (Join-Path $gameDir 'Cult Of The Lamb.exe'))) {
        throw "This is not the Cult of the Lamb folder: no 'Cult Of The Lamb.exe' in $gameDir."
    }
    if (Test-BepInExCorrect $gameDir) {
        Write-Output 'BepInEx for Cult of the Lamb is already installed. Nothing to do.'
        exit 0
    }
    if (@(Get-Process -Name 'Cult Of The Lamb' -ErrorAction SilentlyContinue).Count -gt 0) {
        throw 'Cult of the Lamb is running. Close it completely, then install again.'
    }

    # Add TLS 1.2 to whatever the system allows, rather than replacing it.
    $protocols = [Net.ServicePointManager]::SecurityProtocol
    if ($protocols -ne [Net.SecurityProtocolType]::SystemDefault) {
        [Net.ServicePointManager]::SecurityProtocol = $protocols -bor [Net.SecurityProtocolType]::Tls12
    }

    $temp = Join-Path $env:TEMP ('cultaccess-bepinex-' + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $temp -Force | Out-Null
    try {
        Write-Output 'Downloading BepInEx for Cult of the Lamb 5.4.2101 from Thunderstore...'
        $zip = Join-Path $temp 'bepinex.zip'
        Invoke-WebRequest -Uri $packUrl -OutFile $zip -TimeoutSec 180 -UseBasicParsing
        $actual = (Get-FileHash $zip -Algorithm SHA256).Hash
        if ($actual -ne $packHash) {
            throw "The BepInEx download is not the expected file (SHA-256 $actual). Nothing was changed. Security software that inspects downloads can cause this."
        }

        $extract = Join-Path $temp 'extract'
        Expand-Archive -Path $zip -DestinationPath $extract -Force
        $marker = Get-ChildItem $extract -Recurse -Filter 'winhttp.dll' | Select-Object -First 1
        if (-not $marker) { throw 'The BepInEx pack has no winhttp.dll in it. Nothing was changed.' }
        $source = $marker.Directory.FullName

        # Move the old loader aside rather than deleting it, so a failure can put it back.
        $backup = Join-Path $temp 'previous'
        New-Item -ItemType Directory -Path $backup -Force | Out-Null
        $oldCore = Join-Path $gameDir 'BepInEx\core'
        $movedCore = $false
        if (Test-Path $oldCore) {
            Move-Item $oldCore (Join-Path $backup 'core') -Force
            $movedCore = $true
        }
        $movedRoot = @()
        foreach ($name in @('winhttp.dll', 'doorstop_config.ini', '.doorstop_version', 'changelog.txt')) {
            $path = Join-Path $gameDir $name
            if (Test-Path $path) {
                Move-Item $path (Join-Path $backup $name) -Force
                $movedRoot += $name
            }
        }

        try {
            # BepInEx.cfg is replaced by the pack's own, which carries the entrypoint CultAccess
            # needs. BepInEx\plugins, and every mod in it, is left as it is.
            Copy-Item (Join-Path $source '*') -Destination $gameDir -Recurse -Force
            if (-not (Test-BepInExCorrect $gameDir)) {
                throw 'BepInEx was copied in but does not look correct afterwards.'
            }
        }
        catch {
            if ($movedCore -and -not (Test-Path $oldCore)) {
                Move-Item (Join-Path $backup 'core') $oldCore -Force -ErrorAction SilentlyContinue
            }
            foreach ($name in $movedRoot) {
                $path = Join-Path $gameDir $name
                if (-not (Test-Path $path)) {
                    Move-Item (Join-Path $backup $name) $path -Force -ErrorAction SilentlyContinue
                }
            }
            throw
        }
        Write-Output 'BepInEx for Cult of the Lamb installed and checked.'
    }
    finally {
        Remove-Item $temp -Recurse -Force -ErrorAction SilentlyContinue
    }
    exit 0
}
catch {
    Write-Output ('Installing BepInEx failed: ' + $_.Exception.Message)
    exit 1
}
