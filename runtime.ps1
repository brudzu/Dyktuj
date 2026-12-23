param([Parameter(Mandatory=$true)][string]$TempFolder)
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot 'runtime'
if (Test-Path -LiteralPath "$root\.ready") { return }
function Get-VerifiedArchive($Url, $Name, $Hash) {
    $file = Join-Path $TempFolder $Name
    if (!(Test-Path -LiteralPath $file) -or (Get-FileHash -LiteralPath $file).Hash -ne $Hash) {
        & curl.exe -fsSL --retry 3 $Url -o $file
        if ($LASTEXITCODE -ne 0 -or (Get-FileHash -LiteralPath $file).Hash -ne $Hash) { throw "Download failed: $Name" }
    }
    return $file
}
$python = Get-VerifiedArchive 'https://www.python.org/ftp/python/3.13.17/python-3.13.17-embed-amd64.zip' 'python313.zip' '9e35319bffedab8b36ad44d8f377cb4f1733bcec257a0b6d04d94f01486ddb38'
$pip = Get-VerifiedArchive 'https://files.pythonhosted.org/packages/py3/p/pip/pip-26.3.1-py3-none-any.whl' 'pip.zip' '5a08f47025d7d2502ca1434017098ba9ad26ab253cbfde8065aa4accc0d22afb'
Expand-Archive -LiteralPath $python -DestinationPath $root -Force
Expand-Archive -LiteralPath $pip -DestinationPath "$TempFolder\bootstrap" -Force
$paths = @('python313.zip', '.', 'Lib\site-packages')
$pth = Join-Path $root 'python313._pth'
$utf8 = New-Object System.Text.UTF8Encoding($false)
[IO.File]::WriteAllLines($pth, [string[]]($paths + "$TempFolder\bootstrap"), $utf8)
try {
    & "$root\python.exe" -B -m pip --isolated --disable-pip-version-check install --index-url https://pypi.org/simple --no-cache-dir --no-compile --only-binary=:all: --target "$root\Lib\site-packages" --upgrade -r "$PSScriptRoot\requirements.txt"
    if ($LASTEXITCODE -ne 0) { throw 'Python dependency installation failed.' }
} finally {
    [IO.File]::WriteAllLines($pth, [string[]]$paths, $utf8)
}
Set-Content -LiteralPath "$root\.ready" -Value 'Dyktuj 1.0' -Encoding ASCII
