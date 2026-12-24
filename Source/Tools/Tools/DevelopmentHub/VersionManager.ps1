param(
    [ValidateSet("Publish","Install","Play")]
    [string]$Action = "Publish"
)

$ErrorActionPreference = "Stop"
$Root = (Resolve-Path "$PSScriptRoot\..\..").Path
Set-Location -LiteralPath $Root

function Git {
    & git.exe @args
    if ($LASTEXITCODE -ne 0) {
        throw "Git failed: $args"
    }
}

$Versions = Join-Path $Root "Versions"
$Latest = Join-Path $Versions "latest.txt"
$Installed = Join-Path $env:LOCALAPPDATA "CS3\Game"

if ($Action -eq "Publish") {

    if ((Git branch --show-current) -ne "develop") {
        throw "Switch to develop first."
    }

    Git fetch origin develop

    $Local = Git rev-parse HEAD
    $Remote = Git rev-parse origin/develop
    $Base = Git merge-base HEAD origin/develop

    if ($Base -ne $Remote) {
        throw "Remote changes must be integrated first."
    }

    if (Get-Process Unity,CS3 -ErrorAction SilentlyContinue) {
        throw "Close Unity and the game first."
    }

    $Version = ((Get-Content "ProjectSettings\ProjectVersion.txt" -TotalCount 1) -split ":",2)[1].Trim()
    $Config = Join-Path $PSScriptRoot "unity.local.txt"

    $Candidates = @(
        "$env:ProgramFiles\Unity $Version\Editor\Unity.exe"
        "$env:ProgramFiles\Unity\Hub\Editor\$Version\Editor\Unity.exe"
    )

    if (Test-Path $Config) {
        $Candidates = @((Get-Content $Config -Raw).Trim()) + $Candidates
    }

    $Unity = $Candidates | Where-Object {
        $_ -and (Test-Path $_)
    } | Select-Object -First 1

    if (!$Unity) { throw "Unity not found" }

    $Build = Join-Path $Root "Builds\CS3Prototype"
    $Log = Join-Path $env:TEMP "CS3-Publish.log"

    Write-Host "[BUILD] Compiling game..." -ForegroundColor Cyan

    $Args = "-batchmode -quit -projectPath `"$Root`" -executeMethod CS3PrototypeBuild.Build -logFile `"$Log`""

    $P = Start-Process $Unity -ArgumentList $Args -Wait -PassThru

    if ($P.ExitCode -ne 0) {
        Get-Content $Log -Tail 80
        throw "Unity build failed"
    }

    foreach ($Required in @("CS3.exe","CS3_Data","UnityPlayer.dll")) {
        if (!(Test-Path (Join-Path $Build $Required))) {
            throw "Missing build component: $Required"
        }
    }

    New-Item -ItemType Directory -Path $Versions -Force | Out-Null

    $Number = 1

    while (Test-Path (Join-Path $Versions "V$Number")) {
        $Number++
    }

    $Name = "V$Number"
    $Target = Join-Path $Versions $Name

    New-Item -ItemType Directory -Path $Target | Out-Null
    Copy-Item "$Build\*" $Target -Recurse

    @{
        version = $Name
        unity = $Version
        created = (Get-Date).ToString("o")
        executable = "CS3.exe"
        sourceCommit = $Local
    } | ConvertTo-Json | Set-Content "$Target\version.json" -Encoding UTF8

    Set-Content $Latest $Name -Encoding ASCII

    Git lfs install --local
    Git lfs track "Versions/**"
    Git add -- .gitattributes
    Git add -f -- Versions

    Git commit -m "Publish CS3 game $Name"
    Git push origin develop

    Write-Host "[SUCCESS] Published $Name" -ForegroundColor Green
}

if ($Action -eq "Install") {

    if (Get-Process CS3 -ErrorAction SilentlyContinue) {
        throw "Close the game before updating."
    }

    Git pull --ff-only origin develop
    Git lfs pull

    if (!(Test-Path $Latest)) {
        throw "No published game version found."
    }

    $Name = (Get-Content $Latest -Raw).Trim()

    if ($Name -notmatch "^V[0-9]+$") {
        throw "Invalid version."
    }

    $Source = Join-Path $Versions $Name

    foreach ($Required in @("CS3.exe","CS3_Data","UnityPlayer.dll")) {
        if (!(Test-Path (Join-Path $Source $Required))) {
            throw "Incomplete game package."
        }
    }

    $Target = Join-Path $Installed $Name
    New-Item -ItemType Directory -Path $Target -Force | Out-Null
    Copy-Item "$Source\*" $Target -Recurse -Force

    Set-Content "$Installed\latest.txt" $Name -Encoding ASCII

    $Desktop = [Environment]::GetFolderPath("Desktop")
    $Shell = New-Object -ComObject WScript.Shell
    $Link = $Shell.CreateShortcut("$Desktop\CS3.lnk")
    $Link.TargetPath = Join-Path $Target "CS3.exe"
    $Link.WorkingDirectory = $Target
    $Link.Save()

    Write-Host "[SUCCESS] Installed $Name" -ForegroundColor Green
}

if ($Action -eq "Play") {

    if (!(Test-Path "$Installed\latest.txt")) {
        throw "Install the game first."
    }

    $Name = (Get-Content "$Installed\latest.txt" -Raw).Trim()

    if ($Name -notmatch "^V[0-9]+$") {
        throw "Invalid version."
    }

    $Exe = Join-Path $Installed "$Name\CS3.exe"

    if (!(Test-Path $Exe)) {
        throw "Game executable missing."
    }

    Start-Process $Exe -WorkingDirectory (Split-Path $Exe)
}
