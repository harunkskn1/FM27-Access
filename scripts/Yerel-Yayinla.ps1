#Requires -Version 7.2
[CmdletBinding()]
param()

. "$PSScriptRoot/LocalWorkflow.ps1"
Start-LocalLog 'Yayınlama'
try {
    $version = ([xml](Get-Content -LiteralPath "$WorkflowRoot/Directory.Build.props" -Raw)).SelectSingleNode('/Project/PropertyGroup/Version').InnerText
    if ($version -cnotmatch '^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$') {
        throw 'Yayınlama için X.Y.Z biçiminde bir kararlı sürüm gerekiyor.'
    }

    $commit = & git -C $WorkflowRoot rev-parse --verify HEAD
    if ($LASTEXITCODE -ne 0 -or $commit -cnotmatch '^[0-9a-f]{40}$') {
        throw 'Kaynak kodunun Git kaydı doğrulanamadı.'
    }
    $changes = & git -C $WorkflowRoot status --porcelain
    if ($LASTEXITCODE -ne 0 -or $changes) { throw 'Önce kaynak değişikliklerini Git kaydına alın.' }

    $artifactRoot = Join-Path $WorkflowRoot 'artifacts'
    if (!(Test-Path -LiteralPath $artifactRoot -PathType Container)) {
        throw 'Önce Yerel-Paketle.ps1 ile dağıtım paketi hazırlayın.'
    }
    $distribution = Get-ChildItem -LiteralPath $artifactRoot -Directory -Filter "local-distribution-$version-*" |
        Sort-Object Name -Descending |
        Where-Object {
            $receipt = Join-Path $_.FullName 'build-info.json'
            if (Test-Path -LiteralPath $receipt -PathType Leaf) {
                $build = Get-Content -LiteralPath $receipt -Raw | ConvertFrom-Json
                $build.version -eq $version -and $build.commit -eq $commit -and $build.runId -eq 'local'
            }
        } | Select-Object -First 1
    if (!$distribution) {
        throw "Bu Git kaydı için $version paketi bulunamadı. Önce Yerel-Derle.ps1, ardından Yerel-Paketle.ps1 çalıştırın."
    }

    Write-Host "Sürüm: $version"
    Write-Host "Paket: $($distribution.FullName)"
    Write-Host 'Paketin içeriği, SHA-256 değerleri ve Git kaydı doğrulanıyor.'
    & "$PSScriptRoot/verify-distribution.ps1" -Path $distribution.FullName -ExpectedCommit $commit -ExpectedRunId local -ExpectedVersion $version

    $nodeExe = (Resolve-Path -LiteralPath "$WorkflowRoot/../node-v22.22.2-win-x64/node.exe").Path
    Write-Host 'GitHub yayını hazırlanıyor. Hedef: harunkskn1/FM27-Access.'
    & $nodeExe "$PSScriptRoot/publish-local.cjs" $distribution.FullName $version $commit
    if ($LASTEXITCODE -ne 0) { throw 'GitHub yayınlama işlemi doğrulanamadı. Ayrıntılar yukarıda ve günlük dosyasında.' }
    Write-Host "BAŞARILI. FM27 Access $version GitHub'da doğrulandı."
} catch {
    Write-Host "HATA. $($_.Exception.Message)"
    throw
} finally {
    Stop-LocalLog
}
