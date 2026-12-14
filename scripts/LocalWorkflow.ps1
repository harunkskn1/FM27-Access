#Requires -Version 7.2
$ErrorActionPreference = 'Stop'
$WorkflowRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$bundledDotNet = [IO.Path]::GetFullPath((Join-Path $WorkflowRoot '../dotnet/dotnet.exe'))
if (Test-Path -LiteralPath $bundledDotNet) {
    $env:DOTNET_ROOT = [IO.Path]::GetDirectoryName($bundledDotNet)
    $env:PATH = $env:DOTNET_ROOT + [IO.Path]::PathSeparator + $env:PATH
}
. "$PSScriptRoot/Common.ps1"
function Get-LocalReleaseVersion {
    $props = [xml](Get-Content -LiteralPath "$WorkflowRoot/Directory.Build.props" -Raw)
    $version = $props.SelectSingleNode('/Project/PropertyGroup/Version').InnerText.Trim()
    if ($version -cnotmatch '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$') {
        throw 'Dağıtım için X.Y.Z biçiminde bir kararlı sürüm gerekiyor.'
    }
    return $version
}
function Get-SourceFingerprint {
    $files = & git -C $WorkflowRoot ls-files
    if ($LASTEXITCODE -ne 0) { throw 'Kaynak dosyaları Git üzerinden okunamadı.' }
    $lines = foreach ($file in $files) {
        $path = Join-Path $WorkflowRoot $file
        if (!(Test-Path -LiteralPath $path -PathType Leaf)) { throw "Kaynak dosyası eksik: $file" }
        "$file $((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash)"
    }
    $bytes = [Text.Encoding]::UTF8.GetBytes(($lines -join "
"))
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
}
function Confirm-LocalBuild {
    $receipt = Join-Path $WorkflowRoot 'artifacts/local-workflow/build.json'
    if (!(Test-Path -LiteralPath $receipt)) { throw 'Önce Yerel-Derle.ps1 çalıştırın.' }
    $saved = Get-Content -LiteralPath $receipt -Raw | ConvertFrom-Json
    if ($saved.source -ne (Get-SourceFingerprint)) { throw 'Kaynak kodu değişmiş. Önce yeniden derleyin.' }
    foreach ($file in $saved.outputs) {
        if (!(Test-Path -LiteralPath $file.path) -or
            (Get-FileHash -LiteralPath $file.path).Hash -ne $file.hash) {
            throw 'Derleme çıktıları değişmiş veya eksik. Yeniden derleyin.'
        }
    }
    return $saved
}
function Start-LocalLog([string]$Step) {
    $directory = Join-Path $WorkflowRoot 'artifacts/local-workflow'
    New-Item -ItemType Directory -Force $directory | Out-Null
    $script:WorkflowLog = Join-Path $directory ("$Step-" + (Get-Date -Format 'yyyyMMdd-HHmmss-fff') + '.txt')
    Start-Transcript -Path $script:WorkflowLog | Out-Null
    Write-Host "Başlıyor: $Step"
}
function Stop-LocalLog {
    Write-Host "Günlük dosyası: $script:WorkflowLog"
    Stop-Transcript | Out-Null
}
