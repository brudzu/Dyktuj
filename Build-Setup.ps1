[CmdletBinding()]
param(
    [switch]$Online,
    [string]$Compiler,
    [string]$CrtDirectory,
    [string]$PreparedRuntime,
    [string]$Output = (Join-Path $PSScriptRoot 'artifacts')
)
$ErrorActionPreference = 'Stop'
if (!$Compiler) {
    $Compiler = @(
        (Get-Command ISCC.exe -ErrorAction SilentlyContinue).Source
        "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
        "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
    ) | Where-Object { $_ -and (Test-Path -LiteralPath $_) } | Select-Object -First 1
}
if (!$Compiler) { throw 'Install Inno Setup 6.7 with Polish language files or pass -Compiler.' }
if (!$CrtDirectory) {
    $CrtDirectory = Get-ChildItem -Directory -Path "$env:ProgramFiles\Microsoft Visual Studio\*\*\VC\Redist\MSVC\*\x64\Microsoft.VC*.CRT" |
        Sort-Object { [version]$_.Parent.Parent.Name } -Descending | Select-Object -First 1 -ExpandProperty FullName
}
if (!$CrtDirectory -or !(Test-Path -LiteralPath "$CrtDirectory\msvcp140.dll")) {
    throw 'Pass -CrtDirectory pointing to the x64 Microsoft.VC*.CRT redistributable from Visual Studio.'
}

$root = $PSScriptRoot
$version = ([xml](Get-Content -LiteralPath "$root\src\Dyktuj.csproj" -Raw)).Project.PropertyGroup.Version
$id = 'dyktuj-package-' + [guid]::NewGuid().ToString('N')
$temp = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
$scratch = Join-Path $temp $id
$null = New-Item -ItemType Directory -Path $scratch
try {
    if ($Online) {
        if ($PreparedRuntime) { throw 'The web installer always uses the verified package manifest.' }
        & "$root\installer\Build-Web.ps1" -Compiler $Compiler -CrtDirectory $CrtDirectory -Output $Output -Scratch $scratch -Version $version
        return
    }

    # Use a private lock file with an empty RID section. The pinned NuGet dependencies stay locked.
    $lock = Get-Content -LiteralPath "$root\src\packages.lock.json" -Raw | ConvertFrom-Json
    $tfm = $lock.dependencies.PSObject.Properties.Name | Select-Object -First 1
    $lock.dependencies | Add-Member -NotePropertyName "$tfm/win-x64" -NotePropertyValue @{}
    $lock | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath "$scratch\packages.lock.json" -Encoding UTF8
    & dotnet.exe publish "$root\src\Dyktuj.csproj" -c Release -r win-x64 --self-contained true -o "$scratch\app" `
        --artifacts-path "$scratch\artifacts" --source https://api.nuget.org/v3/index.json `
        "-p:NuGetLockFilePath=$scratch\packages.lock.json" -p:RestoreLockedMode=true -p:UseSharedCompilation=false -p:SatelliteResourceLanguages=pl
    if ($LASTEXITCODE -ne 0) { throw 'Self-contained Windows build failed.' }

    # Include the license files from the exact .NET runtime packs selected by the SDK.
    $assets = Get-Content -LiteralPath "$scratch\artifacts\obj\Dyktuj\project.assets.json" -Raw | ConvertFrom-Json
    $packs = $assets.project.frameworks.PSObject.Properties.Value.downloadDependencies
    foreach ($pack in $packs | Where-Object name -Match '^Microsoft\.(NETCore|WindowsDesktop)\.App\.Runtime\.win-x64$') {
        $packVersion = $pack.version.Split(',')[0].TrimStart('[')
        $packPath = Join-Path $assets.project.restore.packagesPath "$($pack.name)\$packVersion"
        $notices = New-Item -ItemType Directory -Force -Path "$scratch\app\licenses\$($pack.name)"
        Get-ChildItem -LiteralPath $packPath -File | Where-Object Name -Match '^(LICENSE|THIRD-PARTY-NOTICES)' |
            Copy-Item -Destination $notices.FullName
    }

    if ($PreparedRuntime) {
        # Only pass a clean runtime generated with the current runtime.ps1 and requirements.txt.
        $PreparedRuntime = (Resolve-Path -LiteralPath $PreparedRuntime).Path
        if (!(Test-Path -LiteralPath "$PreparedRuntime\.ready")) { throw 'Incomplete Python environment.' }
        Copy-Item -LiteralPath $PreparedRuntime -Destination "$scratch\runtime" -Recurse
    } else {
        Copy-Item -LiteralPath "$root\runtime.ps1","$root\requirements.txt" -Destination $scratch
        & "$scratch\runtime.ps1" -TempFolder $scratch
    }
    Copy-Item -Path "$CrtDirectory\*.dll" -Destination "$scratch\runtime" -Force
    & "$scratch\runtime\python.exe" -B -c "import faster_whisper, ctranslate2, onnxruntime"
    if ($LASTEXITCODE -ne 0) { throw 'Python dependency test failed.' }

    $destination = (New-Item -ItemType Directory -Force -Path $Output).FullName
    & $Compiler /Q "/DPayload=$scratch" "/DAppVersion=$version" "/O$destination" "$root\Dyktuj.iss"
    if ($LASTEXITCODE -ne 0) { throw 'Inno Setup compilation failed.' }
    $setup = Join-Path $destination 'Dyktuj-Setup.exe'
    $digest = (Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash
    "$digest  Dyktuj-Setup.exe" | Set-Content -LiteralPath "$setup.sha256" -Encoding ASCII
    Write-Output "Installer: $setup"
    Write-Output "SHA256: $digest"
} finally {
    $actual = (Resolve-Path -LiteralPath $scratch).Path
    if ($actual -eq (Join-Path $temp $id) -and !((Get-Item -LiteralPath $scratch).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        Remove-Item -LiteralPath $actual -Recurse -Force
    }
}
