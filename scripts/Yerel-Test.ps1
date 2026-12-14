#Requires -Version 7.2
[CmdletBinding()]
param([string]$Filter)
. "$PSScriptRoot/LocalWorkflow.ps1"
Start-LocalLog 'Test'
try {
    $null = Confirm-LocalBuild
    Write-Host 'Önceden derlenen otomatik testler çalıştırılıyor.'
    $arguments = @('test',"$WorkflowRoot/FM27Access.Tests",'-c','Release','--no-build','--no-restore','--nologo',
        '--logger','trx;LogFileName=tests.trx','--results-directory',"$WorkflowRoot/artifacts/local-workflow/test-results")
    if ($Filter) { $arguments += @('--filter',$Filter) }
    Invoke-DotNet -Arguments $arguments
    Write-Host 'BAŞARILI. Seçilen otomatik testler geçti. Gerçek NVDA ve oyun testi ayrıca yapılmalıdır.'
} catch { Write-Host "HATA. Testler tamamlanamadı veya başarısız oldu. $($_.Exception.Message)"; throw }
finally { Stop-LocalLog }
