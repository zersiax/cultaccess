<#
.SYNOPSIS
    Build the Accessibility Mod Manager package for a release.

.DESCRIPTION
    Produces dist\CultAccess-v<version>-amm.zip. The mod files are taken from the tester zip
    that scripts\package.ps1 built, so both downloads carry identical bytes. They are laid out
    as they sit in the game folder (BepInEx\plugins\CultAccess, with the manual, the player
    changelog and the licences beside the DLL), together with packaging\amm\install-bepinex.ps1,
    which the catalog runs before installing to put the Cult of the Lamb BepInEx pack in place.
    The script sits in the plugin folder too: the builder installs every top-level folder of
    the source, and a loose scripts folder in the game's root would be clutter.

    amm-author wraps the folder in the manager's format, using the catalog's settings for the
    game (cult-of-the-lamb), and validates it. Publishing is a separate, deliberate step:
    amm-author release publish.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)] [string] $Version,
    [string] $AmmAuthor = (Join-Path $env:USERPROFILE 'amm-author\0.31.0\amm-author-0.31.0-win-x64\amm-author.exe'),
    [string] $Catalog = (Join-Path $env:USERPROFILE 'Duel-Links-Access\accessibility-mods')
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$tester = Join-Path $root "dist\CultAccess-tester-$Version.zip"
if (-not (Test-Path $tester)) {
    Write-Host "Missing $tester. Run scripts\package.ps1 -Version $Version first."
    exit 1
}
if (-not (Test-Path $AmmAuthor)) {
    Write-Host "amm-author not found at $AmmAuthor. Pass -AmmAuthor with its path."
    exit 1
}

$work = Join-Path $root "dist\amm-stage-$Version"
if (Test-Path $work) { Remove-Item $work -Recurse -Force }
$unpacked = Join-Path $work 'tester'
$source = Join-Path $work 'source'
Expand-Archive -Path $tester -DestinationPath $unpacked

$plugin = Join-Path $source 'BepInEx\plugins\CultAccess'
New-Item -ItemType Directory -Path $plugin -Force | Out-Null
Copy-Item (Join-Path $unpacked 'plugins\CultAccess\*') -Destination $plugin -Recurse -Force
foreach ($doc in @('README.md', 'changelog-for-hoomans.md', 'LICENSE', 'THIRD_PARTY_NOTICES.md')) {
    Copy-Item (Join-Path $unpacked $doc) -Destination $plugin -Force
}
# The catalog declares it as files/BepInEx/plugins/CultAccess/install-bepinex.ps1.
Copy-Item (Join-Path $root 'packaging\amm\install-bepinex.ps1') -Destination $plugin -Force

$out = Join-Path $root "dist\CultAccess-v$Version-amm.zip"
if (Test-Path $out) { Remove-Item $out -Force }
& $AmmAuthor package build --source $source --game cult-of-the-lamb --version $Version --output $out --project $Catalog
if ($LASTEXITCODE -ne 0) { Write-Host 'amm-author could not build the package.'; exit $LASTEXITCODE }
& $AmmAuthor package validate --zip $out --plugin zersiax --game cult-of-the-lamb --version $Version
if ($LASTEXITCODE -ne 0) { Write-Host 'The package did not validate.'; exit $LASTEXITCODE }

Remove-Item $work -Recurse -Force
Write-Host "Built $out"
Write-Host "  $([math]::Round((Get-Item $out).Length / 1KB)) KB, SHA-256 $((Get-FileHash $out -Algorithm SHA256).Hash)"
