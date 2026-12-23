# Run without arguments to audit the manifest and translations offline.
# -Archives points to previously downloaded <name>.zip files for an additional payload audit.
param([string]$Archives)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$packages = Get-Content -Raw -LiteralPath "$root\installer\WebDependencies.json" | ConvertFrom-Json
$strings = Get-Content -LiteralPath "$root\installer\WebWizard.iss" -Encoding UTF8
$hosts = @{engine='files.pythonhosted.org';gpu='files.pythonhosted.org';dotnet='builds.dotnet.microsoft.com';python='www.python.org'}
if ($Archives) { Add-Type -AssemblyName System.IO.Compression.FileSystem }
foreach ($pkg in $packages) {
    $url = [Uri]$pkg.url
    if ($url.Scheme -ne 'https' -or $url.Host -ne $hosts[$pkg.group] -or $pkg.sha256 -notmatch '^[a-f0-9]{64}$') {
        throw "Unexpected source or digest for $($pkg.name)"
    }
    $key = 'Why_' + $pkg.name.Replace('-', '_')
    foreach ($lang in 'pl','en') {
        if (@($strings | Where-Object { $_ -match "^$lang\.$key=.+" }).Count -ne 1) {
            throw "Missing or duplicate translation for $lang.$key"
        }
    }
    if (!$Archives) { continue }
    $file = Get-Item -LiteralPath (Join-Path $Archives "$($pkg.name).zip")
    if ($file.Length -ne $pkg.bytes -or (Get-FileHash -LiteralPath $file.FullName).Hash -ne $pkg.sha256) {
        throw "Size or SHA-256 mismatch for $($pkg.name)"
    }
    $archive = [IO.Compression.ZipFile]::OpenRead($file.FullName)
    try {
        $size = ($archive.Entries | Measure-Object -Property Length -Sum).Sum
        if ($size -ne $pkg.expanded) { throw "Uncompressed size mismatch for $($pkg.name)" }
        foreach ($entry in $archive.Entries) {
            if ($entry.FullName -match '(^[\\/]|:|(^|[\\/])\.\.[\\/]|\.data[\\/])') {
                throw "Unsafe path or unsupported wheel relocation in $($pkg.name)"
            }
        }
        foreach ($dll in $pkg.reuse) {
            $inputStream = $archive.GetEntry($dll.file).Open()
            try { $hash = (Get-FileHash -InputStream $inputStream).Hash }
            finally { $inputStream.Dispose() }
            if ($hash -ne $dll.sha256) { throw "Invalid fingerprint for $($dll.file)" }
        }
    } finally { $archive.Dispose() }
}
Write-Output "Validated $($packages.Count) download entries and both installer languages."
