[CmdletBinding(SupportsShouldProcess=$true)]
param([switch]$RemoveSettings)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath $PSScriptRoot).Path
$exe = Join-Path $root 'app\Dyktuj.exe'
if (!(Test-Path -LiteralPath (Join-Path $root 'src\Dyktuj.csproj'))) { throw 'Invalid project directory.' }
if (Get-Process -Name Dyktuj -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe }) {
    throw 'Close Dyktuj from its tray menu first.'
}
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
$cmd = [Microsoft.Win32.Registry]::GetValue('HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run','Dyktuj',$null)
if ($cmd -eq ('"' + $exe + '"') -and $PSCmdlet.ShouldProcess('Dyktuj','Disable startup')) {
    Remove-ItemProperty -LiteralPath $runKey -Name Dyktuj
}
$shortcut = Join-Path ([Environment]::GetFolderPath('Programs')) 'Dyktuj.lnk'
if (Test-Path -LiteralPath $shortcut) {
    $shell = New-Object -ComObject WScript.Shell
    if ($shell.CreateShortcut($shortcut).TargetPath -eq $exe -and $PSCmdlet.ShouldProcess($shortcut,'Remove shortcut')) {
        Remove-Item -LiteralPath $shortcut
    }
}
foreach ($name in @('runtime','app')) {
    $path = Join-Path $root $name
    if (!(Test-Path -LiteralPath $path)) { continue }
    $entry = Get-Item -LiteralPath $path
    if ($entry.FullName -ne "$root\$name" -or $entry.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Unexpected directory: $path" }
    $marker = if ($name -eq 'runtime') { '.ready' } else { 'Dyktuj.exe' }
    if (!(Test-Path -LiteralPath (Join-Path $path $marker))) { throw "Unexpected folder contents: $path" }
    if ($PSCmdlet.ShouldProcess($entry.FullName,'Remove Dyktuj application files')) {
        Remove-Item -LiteralPath $entry.FullName -Recurse -Force
    }
}
if ($RemoveSettings) {
    $config = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Dyktuj\ustawienia.json'
    if ((Test-Path -LiteralPath $config) -and $PSCmdlet.ShouldProcess($config,'Remove preferences')) {
        Remove-Item -LiteralPath $config
    }
}
Write-Output 'Source files and any recordings are preserved. Buzz is unchanged.'