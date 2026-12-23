[CmdletBinding()]
param([switch]$Rebuild,[switch]$NoShortcut)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$exe = Join-Path $root 'app\Dyktuj.exe'
if (Get-Process -Name Dyktuj -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe }) {
    throw 'Close Dyktuj from its tray menu before installing.'
}
if (!(Get-Command dotnet.exe -ErrorAction SilentlyContinue) -or
    !(& dotnet.exe --list-runtimes | Where-Object { $_ -match '^Microsoft\.WindowsDesktop\.App 10\.' })) {
    throw 'Install the x64 .NET 10 Desktop Runtime from https://dotnet.microsoft.com/download/dotnet/10.0'
}
$tempId = 'dyktuj-' + [guid]::NewGuid().ToString('N')
$scratch = Join-Path ([IO.Path]::GetTempPath()) $tempId
$null = New-Item -ItemType Directory -Path $scratch
$previousEnv = @{}
foreach ($key in 'DOTNET_CLI_TELEMETRY_OPTOUT','DOTNET_GENERATE_ASPNET_CERTIFICATE','DOTNET_NOLOGO','DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE','DOTNET_CLI_HOME','NUGET_PACKAGES') {
    $previousEnv[$key] = [Environment]::GetEnvironmentVariable($key)
}
try {
    if ($Rebuild -or !(Test-Path -LiteralPath $exe)) {
        $env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
        $env:DOTNET_GENERATE_ASPNET_CERTIFICATE='false'
        $env:DOTNET_NOLOGO='1'
        $env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1'
        $env:DOTNET_CLI_HOME=Join-Path $scratch 'dotnet'
        $env:NUGET_PACKAGES=Join-Path $scratch 'nuget'
        & dotnet.exe publish "$root\src\Dyktuj.csproj" -c Release -o "$root\app" --artifacts-path "$scratch\artifacts" --source https://api.nuget.org/v3/index.json -p:RestoreLockedMode=true -p:UseSharedCompilation=false -p:NuGetAudit=false
        if ($LASTEXITCODE -ne 0) { throw 'Build failed. Check .NET 10 SDK and NuGet.' }
    }
    & "$root\runtime.ps1" -TempFolder $scratch
    if (!(Test-Path -LiteralPath "$root\runtime\python.exe") -or !(Test-Path -LiteralPath "$root\app\worker.py")) { throw 'Incomplete installation.' }
    if (!$NoShortcut) {
        $programs = [Environment]::GetFolderPath('Programs')
        $shell = New-Object -ComObject WScript.Shell
        $linkPath = Join-Path $programs 'Dyktuj.lnk'
        $link = $shell.CreateShortcut($linkPath)
        if ((Test-Path -LiteralPath $linkPath) -and $link.TargetPath -ne $exe) {
            throw 'A Start Menu shortcut named Dyktuj already exists at a different location. Use -NoShortcut.'
        }
        $link.TargetPath=$exe
        $link.WorkingDirectory=Join-Path $root 'app'
        $link.Description='Dyktuj - lokalna transkrypcja'
        $link.IconLocation="$exe,0"
        $link.Save()
        Write-Output "Shortcut: $linkPath"
    }
    Write-Output "Installed: $exe"
} finally {
    foreach ($key in $previousEnv.Keys) { [Environment]::SetEnvironmentVariable($key, $previousEnv[$key]) }
    $expected = [IO.Path]::GetFullPath((Join-Path ([IO.Path]::GetTempPath()) $tempId))
    if ((Resolve-Path -LiteralPath $scratch).Path -eq $expected -and !((Get-Item -LiteralPath $scratch).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        Remove-Item -LiteralPath $scratch -Recurse -Force
    }
}