<#
.SYNOPSIS
    Builds and starts a C64 game trainer, and optionally VICE with the game.

.EXAMPLE
    .\Run.ps1
    Shows a menu of trainers, then builds and starts the one you choose.

.EXAMPLE
    .\Run.ps1 -Trainer Ghostbusters -Play -Numpad
    Starts the trainer, and VICE with the Ghostbusters disk and the number pad as the joystick.

.EXAMPLE
    .\Run.ps1 -Test
    Builds everything and runs the checks. No emulator is needed.
#>
[CmdletBinding()]
param(
    # Name or number from the menu. The start of the name is enough.
    [string]$Trainer,
    # Also start VICE with the game's disk.
    [switch]$Play,
    # With -Play: use the number pad as the joystick (8, 2, 4, 6 to move, 0 to fire), in the port the game uses.
    [switch]$Numpad,
    # With -Play: a disk image to use instead of the one in .game.
    [string]$Disk,
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release',
    # Delete bin and obj folders first.
    [switch]$Clean,
    # Start the trainer that is already built.
    [switch]$NoBuild,
    # Build, but don't start anything.
    [switch]$NoRun,
    # Run the checks instead of a trainer.
    [switch]$Test,
    # Make a self-contained single-file program in the publish folder.
    [switch]$Publish,
    # List the trainers and stop.
    [switch]$List
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$solution = Join-Path $root 'GameTrainersC64.sln'

$trainers = @(
    [pscustomobject]@{ Name = 'Ghostbusters';              Project = 'GhostbustersTrainer';          Port = 1; Disk = 'Ghostbusters.d64' }
    [pscustomobject]@{ Name = 'Phantoms of the Asteroid';  Project = 'PhantomsOfTheAsteroidTrainer'; Port = 2; Disk = 'phantoms.d64' }
    [pscustomobject]@{ Name = 'Raid Over Moscow';          Project = 'RaidOverMoscowTrainer';        Port = 2; Disk = 'Raid Over Moscow [REM].d64' }
    [pscustomobject]@{ Name = 'Kung-Fu Master';            Project = 'KungFuMasterTrainer';          Port = 2; Disk = 'KUFU!FAC.D64' }
    [pscustomobject]@{ Name = 'Master of Magic';           Project = 'MasterOfMagicTrainer';         Port = 2; Disk = 'Masmagic.d64' }
    [pscustomobject]@{ Name = "The Bard's Tale";           Project = 'BardsTaleTrainer';             Port = 0; Disk = 'bt-2.d64' }
    [pscustomobject]@{ Name = 'Kane';                      Project = 'KaneTrainer';                  Port = 2; Disk = 'Kane.d64' }
    [pscustomobject]@{ Name = 'Karateka';                  Project = 'KaratekaTrainer';              Port = 2; Disk = 'Karateka.d64' }
    [pscustomobject]@{ Name = 'The Movie Monster Game';    Project = 'MovieMonsterTrainer';          Port = 2; Disk = 'Movie Monster Game.d64' }
    [pscustomobject]@{ Name = 'Transformers';              Project = 'TransformersTrainer';          Port = 2; Disk = 'Transformers.d64' }
    [pscustomobject]@{ Name = 'Jet Set Willy';             Project = 'JetSetWillyTrainer';           Port = 2; Disk = 'JETSETW1.T64' }
    [pscustomobject]@{ Name = 'Centauri Alliance';         Project = 'CentauriAllianceTrainer';      Port = 0; Disk = 'caboot.d64' }
    [pscustomobject]@{ Name = 'Killed Until Dead';         Project = 'KilledUntilDeadTrainer';       Port = 2; Disk = 'Killed_Until_Dead_1986_Accolade_cr_EMU.d64' }
    [pscustomobject]@{ Name = "Ghosts 'n Goblins";         Project = 'GhostsNGoblinsTrainer';        Port = 2; Disk = 'GHOSTNG1.D64' }
    [pscustomobject]@{ Name = 'Karate Champ';              Project = 'KarateChampTrainer';           Port = 2; Disk = 'KARATECH.D64' }
    [pscustomobject]@{ Name = 'Pitstop II';                Project = 'PitstopIITrainer';             Port = 2; Disk = 'PITSTOP2.T64' }
    [pscustomobject]@{ Name = 'The Last Ninja';            Project = 'LastNinjaTrainer';             Port = 2; Disk = 'LNINJA1A.D64' }
    [pscustomobject]@{ Name = '1942';                      Project = 'NineteenFortyTwoTrainer';      Port = 2; Disk = '1942.D64' }
    [pscustomobject]@{ Name = '1943: One Year After';      Project = 'NineteenFortyThreeTrainer';    Port = 2; Disk = '1943.T64' }
    [pscustomobject]@{ Name = 'Commando';                  Project = 'CommandoTrainer';              Port = 2; Disk = 'Commando.t64' }
    [pscustomobject]@{ Name = 'Pitfall Adv';               Project = 'PitfallAdvTrainer';            Port = 0; Disk = 'PITFALLA.T64' }
    [pscustomobject]@{ Name = 'Pitfall II: Lost Caverns';  Project = 'PitfallIITrainer';             Port = 1; Disk = 'PITFALL2.T64' }
    [pscustomobject]@{ Name = 'River Raid';                Project = 'RiverRaidTrainer';             Port = 1; Disk = 'RIVERRAI.D64' }
    [pscustomobject]@{ Name = 'Spy Hunter';                Project = 'SpyHunterTrainer';             Port = 1; Disk = 'SPYH.D64' }
)

function Show-Menu {
    for ($i = 0; $i -lt $trainers.Count; $i++) { Write-Host ('{0,3}  {1}' -f ($i + 1), $trainers[$i].Name) }
}

function Select-Trainer([string]$Choice) {
    $number = 0
    if ([int]::TryParse($Choice, [ref]$number) -and $number -ge 1 -and $number -le $trainers.Count) { return $trainers[$number - 1] }
    $found = @($trainers | Where-Object { $Choice -and ($_.Name.StartsWith($Choice, 'OrdinalIgnoreCase') -or $_.Project.StartsWith($Choice, 'OrdinalIgnoreCase')) })
    if ($found.Count -eq 1) { return $found[0] }
    throw "There is no trainer called '$Choice'. Use .\Run.ps1 -List to see them."
}

function Invoke-DotNet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($args[0]) failed." }
}

function Find-Vice {
    $onPath = Get-Command x64sc -ErrorAction SilentlyContinue
    if ($onPath) { return $onPath.Source }
    $folders = @((Join-Path $root '.tools'), (Join-Path $env:LOCALAPPDATA 'Microsoft\WinGet\Packages'), 'C:\Tools') | Where-Object { Test-Path -LiteralPath $_ }
    foreach ($folder in $folders) {
        $exe = Get-ChildItem -LiteralPath $folder -Recurse -Depth 5 -Filter x64sc.exe -File -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($exe) { return $exe.FullName }
    }
    throw 'VICE was not found. Install it with: winget install --id VICE-Team.VICE.GTK3 --exact'
}

function Start-Game($Selected) {
    $image = if ($Disk) { $Disk } else { Join-Path $root ".game\$($Selected.Disk)" }
    if (-not (Test-Path -LiteralPath $image)) { throw "The disk image was not found: $image`nPut it there, or name one with -Disk." }
    $arguments = @()
    if ($Numpad -and $Selected.Port -in 1, 2) { $arguments += if ($Selected.Port -eq 1) { '-joydev1', '1', '-joydev2', '0' } else { '-joydev1', '0', '-joydev2', '1' } }
    $arguments += '-autostart', ('"{0}"' -f (Resolve-Path -LiteralPath $image).ProviderPath)
    Start-Process -FilePath (Find-Vice) -ArgumentList $arguments
}

if ($List) { Show-Menu; return }

if ($Clean) {
    Get-ChildItem -LiteralPath (Join-Path $root 'src'), (Join-Path $root 'test') -Recurse -Directory -Include bin, obj |
        Where-Object { Test-Path -LiteralPath $_.FullName } |
        Remove-Item -Recurse -Force -Confirm:$false
}

if ($Test) {
    if (-not $NoBuild) { Invoke-DotNet build $solution -c $Configuration -v quiet --nologo }
    & dotnet run --project (Join-Path $root 'test\FormatCheck') -c $Configuration --no-build
    exit $LASTEXITCODE
}

if (-not $Trainer) {
    Show-Menu
    $Trainer = Read-Host 'Which trainer'
}
$selected = Select-Trainer $Trainer
$project = Join-Path $root "src\$($selected.Project)\$($selected.Project).csproj"

if ($Publish) {
    $output = Join-Path $root "publish\$($selected.Project)"
    Invoke-DotNet publish $project -c Release -r win-x64 --self-contained '-p:PublishSingleFile=true' '-p:IncludeNativeLibrariesForSelfExtract=true' -o $output -v quiet --nologo
    Write-Host "Published to $output"
    return
}

if (-not $NoBuild) { Invoke-DotNet build $project -c $Configuration -v quiet --nologo }
if ($NoRun) { return }

$exe = Join-Path $root "src\$($selected.Project)\bin\$Configuration\net8.0-windows\$($selected.Project).exe"
if (-not (Test-Path -LiteralPath $exe)) { throw "$($selected.Name) has not been built. Run this again without -NoBuild." }
if ($Play) { Start-Game $selected }
Start-Process -FilePath $exe
