param([switch]$Test)
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { throw 'Missing 64-bit .NET Framework C# compiler.' }
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force build | Out-Null
    $sources = (Get-ChildItem -Path src -Filter '*.cs').FullName
    $options = @('/nologo','/codepage:65001','/utf8output','/r:System.Runtime.WindowsRuntime.dll','/r:System.Runtime.dll','/r:System.Security.dll','/win32icon:src\box.ico')
    if ($Test) {
        $options += @('/target:exe','/define:TEST,APP','/out:build\Tests.exe')
    } else {
        $options += @('/target:winexe','/define:APP','/optimize+','/out:build\星坞.exe')
    }
    & $compiler @options @sources
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
    if ($Test) {
        Push-Location build
        try {
            Copy-Item ..\src\box.ico .
            & .\Tests.exe --test
            if ($LASTEXITCODE -ne 0) { throw 'Smoke test failed.' }
        } finally { Pop-Location }
    }
} finally { Pop-Location }
