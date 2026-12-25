Clear-Host
Set-StrictMode -Version Latest

if(-not $PSScriptRoot) { throw "Run this from the saved .ps1 file, not by pasting it. Stopped." }

$githubUser = "JoeArrow"
$messageFile = Join-Path $PSScriptRoot "CommitMessage.txt"

function Run
{
    # --------------------------------------------------
    # git writes progress and remote messages to stderr;
    # show them as plain text so PowerShell does not report them as errors.

    # git writes progress and remote messages to stderr. A session that sets $ErrorActionPreference to Stop turns the first such line into a
    # terminating error, which ended this script early. Inside this function only, let those lines through as plain text; the exit code decides.
    $ErrorActionPreference = 'Continue'
    git -C $root @args 2>&1 | ForEach-Object { "$_" }

    if($LASTEXITCODE -ne 0)
    {
        throw "git $args failed (exit code $LASTEXITCODE). Stopped."
    }
}

function Get-GitHubToken
{
    # --------------------------------------------------
    # Uses the GitHub sign-in that Git already stores (Git Credential Manager; a browser sign-in opens if there is none).
    # The request goes through a file with plain line feeds, because Git rejects the carriage returns PowerShell adds to piped text.

    $requestFile = [IO.Path]::GetTempFileName()

    try
    {
        [IO.File]::WriteAllText($requestFile, "protocol=https`nhost=github.com`nusername=$githubUser`n`n")
        $answer = @(cmd /c "git credential fill < `"$requestFile`"")
    }
    finally
    {
        Remove-Item $requestFile
    }

    $line = $answer | Where-Object { $_ -like "password=*" } | Select-Object -First 1

    if(-not $line) { throw "Could not get a GitHub sign-in from Git. Stopped." }

    return $line.Substring("password=".Length)
}

function New-GitHubRemote([string]$name)
{
    # --------------------------------------------------
    # Connects origin to github.com/<user>/<name>, creating a private repository there when there is none.

    [Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12

    $headers = @{ Authorization = "Bearer $(Get-GitHubToken)"; Accept = "application/vnd.github+json"; "User-Agent" = "Commit.ps1" }
    $login = (Invoke-RestMethod -Uri "https://api.github.com/user" -Headers $headers).login

    if($login -ne $githubUser) { throw "Git is signed in to GitHub as '$login', not '$githubUser'. Stopped." }

    try
    {
        Invoke-RestMethod -Uri "https://api.github.com/repos/$githubUser/$name" -Headers $headers | Out-Null
        Write-Host "Using the existing repository $githubUser/$name."
    }
    catch
    {
        $response = $_.Exception.PSObject.Properties["Response"]

        if(-not $response -or -not $response.Value -or [int]$response.Value.StatusCode -ne 404) { throw }

        $body = @{ name = $name; private = $true } | ConvertTo-Json
        Invoke-RestMethod -Method Post -Uri "https://api.github.com/user/repos" -Headers $headers -Body $body -ContentType "application/json" | Out-Null
        Write-Host "Created the private repository $githubUser/$name."
    }

    Run remote add origin "https://github.com/$githubUser/$name.git"
}

# ---------------------
# Check before touching

$message = if(Test-Path $messageFile) { (Get-Content $messageFile -Raw).Trim() } else { "" }

if(-not $message) { throw "Write the message (for example 1670, ATP) in CommitMessage.txt first. Stopped." }

# -------------------------------------
# Create the local repository if needed

# Outside a repository git reports an error here, which is expected, so it must not stop the script.
$ErrorActionPreference = 'Continue'
$root = git -C $PSScriptRoot rev-parse --show-toplevel 2>$null
$isRepository = $LASTEXITCODE -eq 0

# From here on, any failure stops the script.
$ErrorActionPreference = 'Stop'

if(-not $isRepository)
{
    $root = $PSScriptRoot
    Run init -b main
}

$branch = git -C $root branch --show-current

if(-not $branch) { throw "Not on a branch (detached HEAD). Switch to your working branch. Stopped." }

# ----------------------------------------
# Create the GitHub repository if needed

$needsRemote = @(git -C $root remote) -notcontains "origin"

if($needsRemote) { New-GitHubRemote (Split-Path $root -Leaf) }

# ------------
# Commit, push

Run add .

$staged = @(git -C $root diff --cached --name-only)

if($staged.Count -eq 0)
{
    Write-Host "Nothing to commit. CommitMessage.txt was left as it is."
}
else
{
    $bad = @($staged | Where-Object { $_ -match '(^|/)(bin|obj|\.vs)/' })

    if($bad.Count -gt 0)
    {
        Run reset
        throw "Build output would be committed (for example: $(($bad | Select-Object -First 3) -join ', ')). Check .gitignore. Nothing was committed. Stopped."
    }

    # -F reads the message from the file. Passing it with -m breaks on double quotes in Windows PowerShell 5.1.
    Run commit -F $messageFile
    Run push -u origin $branch

    Clear-Content -Path $messageFile
}

# A remote added just now still needs any commits made before it existed.
if($needsRemote -and $staged.Count -eq 0) { Run push -u origin $branch }

Run status --short --branch