#Requires -Version 7.2
[CmdletBinding()]
param()
. "$PSScriptRoot/LocalWorkflow.ps1"
Start-LocalLog 'Paketleme'
try {
    $saved = Confirm-LocalBuild
    if (@(& git -C $WorkflowRoot status --porcelain).Count) {
        throw 'Güvenli dağıtım için kaynak değişikliklerinin Git kaydı tamamlanmış olmalıdır.'
    }
    $version = ([xml](Get-Content -LiteralPath "$WorkflowRoot/Directory.Build.props" -Raw)).Project.PropertyGroup.Version
    $output = Join-Path $WorkflowRoot ("artifacts/local-distribution-$version-" + (Get-Date -Format 'yyyyMMdd-HHmmss'))
    Write-Host 'Mevcut derleme ZIP paketine dönüştürülüyor. Paket ve oyun uyumluluğu kontrolleri çalışacak.'
    & "$PSScriptRoot/package-distribution.ps1" -GamePath $saved.game -OutputPath $output -UseExistingBuild
    Write-Host "BAŞARILI. Yükleyiciden ZIP kur için dosya: $output/FM27Access-v$version.zip"
} catch { Write-Host "HATA. Paket hazırlanamadı. $($_.Exception.Message)"; throw }
finally { Stop-LocalLog }
