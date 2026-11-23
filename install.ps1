param(
    [Parameter(Mandatory)][string]$GameDir,
    [string]$CecilPath,
    [string]$RestoreBackup
)
$ErrorActionPreference = 'Stop'
$managed = (Resolve-Path (Join-Path $GameDir 'LWIW_Data/Managed')).Path
if (Get-Process | Where-Object ProcessName -Match 'LittleWitch|LWIW|Little Witch') {
    throw 'Close the game before installing or restoring.'
}
$hashes = Get-Content (Join-Path $PSScriptRoot 'vanilla-sha256.json') -Raw | ConvertFrom-Json
$gameFiles = @($hashes.PSObject.Properties.Name)
$core = 'WitchGrab.Core.dll'
foreach ($name in $gameFiles) {
    $reference = if ($RestoreBackup) { Join-Path $RestoreBackup $name } else { Join-Path $managed $name }
    if ((Get-FileHash -LiteralPath $reference).Hash -ne $hashes.$name) {
        throw "Unexpected original hash for $name. Use clean Steam build 26607892."
    }
}
if ($RestoreBackup) {
    foreach ($name in $gameFiles) {
        Copy-Item -LiteralPath (Join-Path $RestoreBackup $name) -Destination (Join-Path $managed $name) -Force
    }
    $corePath = Join-Path $managed $core
    if (Test-Path -LiteralPath $corePath) { Remove-Item -LiteralPath $corePath }
    return
}
if (-not $CecilPath) { throw 'Specify -CecilPath pointing to Mono.Cecil.dll.' }
if (Test-Path -LiteralPath (Join-Path $managed $core)) { throw 'Remove the previous WitchGrab installation first.' }
[Reflection.Assembly]::LoadFrom((Resolve-Path $CecilPath).Path) | Out-Null
$stage = Join-Path ([IO.Path]::GetTempPath()) ('witchgrab-' + [guid]::NewGuid())
$null = New-Item -ItemType Directory -Path $stage
& (Join-Path $PSScriptRoot 'patch.ps1') -Managed $managed -Output $stage -Package $PSScriptRoot
& (Join-Path $PSScriptRoot 'patch-movement.ps1') -Managed $managed -Output $stage -Package $PSScriptRoot
& (Join-Path $PSScriptRoot 'patch-broom.ps1') -Managed $managed -Output $stage -Package $PSScriptRoot
& (Join-Path $PSScriptRoot 'patch-fishing.ps1') -Managed $managed -Output $stage -Package $PSScriptRoot
& (Join-Path $PSScriptRoot 'patch-manual-movement.ps1') -Managed $managed -Output $stage -Package $PSScriptRoot
$backup = Join-Path $GameDir ('WitchGrab-backup-' + [guid]::NewGuid())
$null = New-Item -ItemType Directory -Path $backup
foreach ($name in $gameFiles) {
    Copy-Item -LiteralPath (Join-Path $managed $name) -Destination $backup
    if ((Get-FileHash -LiteralPath (Join-Path $backup $name)).Hash -ne $hashes.$name) {
        throw "Backup verification failed for $name."
    }
}
try {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $core) -Destination $managed
    foreach ($name in $gameFiles) {
        Copy-Item -LiteralPath (Join-Path $stage $name) -Destination $managed -Force
    }
    foreach ($name in $gameFiles + $core) {
        $source = if ($name -eq $core) { $PSScriptRoot } else { $stage }
        if ((Get-FileHash -LiteralPath (Join-Path $source $name)).Hash -ne
            (Get-FileHash -LiteralPath (Join-Path $managed $name)).Hash) {
            throw "Install verification failed for $name."
        }
    }
}
catch {
    foreach ($name in $gameFiles) {
        Copy-Item -LiteralPath (Join-Path $backup $name) -Destination $managed -Force
    }
    if (Test-Path -LiteralPath (Join-Path $managed $core)) {
        Remove-Item -LiteralPath (Join-Path $managed $core)
    }
    throw
}
Write-Output "Installed. Backup: $backup"
