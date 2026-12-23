# Invoked by Build-Setup.ps1 -Online. Only the application, the small CRT files,
# the local GPU probe and the installer manifest are built into the bootstrapper.
param(
    [string]$Compiler, [string]$CrtDirectory, [string]$Output,
    [string]$Scratch, [string]$Version
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$packages = Get-Content -LiteralPath "$PSScriptRoot\WebDependencies.json" -Raw | ConvertFrom-Json
$requirements = Get-Content -LiteralPath "$root\requirements.txt"
$entries = @()
$details = @()
$checks = @()
$names = @{}
foreach ($p in $packages) {
    $name = $p.name
    $group = $p.group
    if ($name -notmatch '^[a-z0-9-]+$' -or $names.ContainsKey($name) -or $p.version -notmatch '^[0-9.]+$' -or
        $p.sha256 -notmatch '^[0-9a-f]{64}$' -or [long]$p.bytes -le 0 -or [long]$p.expanded -le 0) {
        throw "Invalid package metadata for $name"
    }
    $names[$name] = $true
    switch ($group) {
        'dotnet' {
            $folder = '{app}\app\dotnet'
            $urlPattern = '^https://builds\.dotnet\.microsoft\.com/dotnet/[a-zA-Z0-9./_-]+-win-x64\.zip$'
        }
        'python' {
            $folder = '{app}\runtime'
            $urlPattern = '^https://www\.python\.org/ftp/python/[0-9.]+/python-[0-9.]+-embed-amd64\.zip$'
        }
        { $_ -in 'engine', 'gpu' } {
            $folder = '{app}\runtime\Lib\site-packages'
            $urlPattern = '^https://files\.pythonhosted\.org/packages/[a-f0-9/]+/[A-Za-z0-9_.-]+\.whl$'
            if ("$name==$($p.version)" -notin $requirements) { throw "Unexpected wheel version for $name" }
        }
        default { throw "Unknown group $group" }
    }
    if ($p.url -notmatch $urlPattern -or $p.url.Contains('..')) { throw "Untrusted source for $name" }
    # Wheels are ZIP archives. These pinned wheels contain no .data relocation trees.
    # Both the wizard and the actual downloads use exactly the same URLs and digests.
    $entries += 'Source: "' + $p.url + '"; DestName: "' + $name + '.zip"; DestDir: "' + $folder +
        '"; Hash: "' + $p.sha256 + '"; ExternalSize: ' + $p.expanded +
        '; Flags: external download extractarchive recursesubdirs ignoreversion; Check: IncludePackage(''' + $group + ''')'
    $details += "  Package('$group', '$name', '$($p.version)', $($p.bytes), '$($p.url)', '$($p.sha256)');"
    foreach ($dll in $p.reuse) {
        if ($group -ne 'gpu' -or $dll.file -notmatch '^nvidia/cublas/bin/[A-Za-z0-9_]+\.dll$' -or
            $dll.sha256 -notmatch '^[a-f0-9]{64}$') { throw 'Invalid GPU file fingerprint' }
        $path = $dll.file.Replace('/', '\')
        $checks += "  if not Matches(Base + '$path', '$($dll.sha256)') then exit;"
    }
}
$expected = @('python','dotnet-runtime','windowsdesktop') + @($requirements | Where-Object {
    $_ -and $_ -notmatch '^nvidia-(cuda-(nvrtc|runtime)|cudnn)-cu12=='
} | ForEach-Object { ($_ -split '==')[0] })
if ($checks.Count -lt 2 -or (Compare-Object $expected @($names.Keys))) { throw 'Incomplete download manifest' }
$entries | Set-Content -LiteralPath "$Scratch\WebFiles.iss" -Encoding ASCII
$details | Set-Content -LiteralPath "$Scratch\WebList.iss" -Encoding ASCII
$checks | Set-Content -LiteralPath "$Scratch\WebCheck.iss" -Encoding ASCII

& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /platform:x64 /optimize+ "/out:$Scratch\Probe.exe" "$PSScriptRoot\Probe.cs"
if ($LASTEXITCODE -ne 0) { throw 'Hardware probe build failed.' }
& dotnet.exe publish "$root\src\Dyktuj.csproj" -c Release -o "$Scratch\app" --artifacts-path "$Scratch\artifacts" `
    --source https://api.nuget.org/v3/index.json -p:WebInstaller=true -p:RestoreLockedMode=true -p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { throw 'App build failed.' }
$null = New-Item -ItemType Directory -Path "$Scratch\crt"
Copy-Item -Path "$CrtDirectory\*.dll" -Destination "$Scratch\crt"
$destination = (New-Item -ItemType Directory -Force -Path $Output).FullName
& $Compiler /Q /DOnline "/DPayload=$Scratch" "/DAppVersion=$Version" "/O$destination" "$root\Dyktuj.iss"
if ($LASTEXITCODE -ne 0) { throw 'Web installer build failed.' }
$setup = Join-Path $destination 'Dyktuj-Web-Setup.exe'
$digest = (Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash
"$digest  Dyktuj-Web-Setup.exe" | Set-Content -LiteralPath "$setup.sha256" -Encoding ASCII
Write-Output "Installer: $setup"
Write-Output "SHA256: $digest"
