#Requires -Version 7.2
[CmdletBinding()]
param([string]$GamePath = 'C:\Program Files (x86)\Steam\steamapps\common\Football Manager 27')
. "$PSScriptRoot/LocalWorkflow.ps1"
Start-LocalLog 'Derleme'
try {
    Write-Host '1 / 3. Oyun uyumluluğu ve Release derlemesi kontrol ediliyor.'
    $env:FM27_SERIAL_BUILD = '1'
    & "$PSScriptRoot/build.ps1" -Configuration Release -GamePath $GamePath
    Write-Host '2 / 3. Companion dağıtım derlemesi hazırlanıyor.'
    Invoke-DotNet -Arguments @('build',"$WorkflowRoot/FM27Access.CompanionApp",'-c','Release','-r','win-x64','-p:FM27DeveloperTools=false','--nologo')
    Write-Host '3 / 3. Derleme kayıtları hazırlanıyor.'
    $outputs = @(Get-ChildItem -LiteralPath $WorkflowRoot -Recurse -File |
        Where-Object { $_.FullName -match '[\/]bin[\/]Release[\/]' -and $_.Extension -in '.dll','.exe','.json' } |
        ForEach-Object { @{path=$_.FullName;hash=(Get-FileHash -LiteralPath $_.FullName).Hash} })
    @{source=(Get-SourceFingerprint);game=[IO.Path]::GetFullPath($GamePath);outputs=$outputs} |
        ConvertTo-Json -Depth 5 | Set-Content -LiteralPath "$WorkflowRoot/artifacts/local-workflow/build.json" -Encoding utf8
    Write-Host 'BAŞARILI. Derleme tamamlandı. Otomatik test için Yerel-Test.ps1 çalıştırabilirsiniz.'
} catch { Write-Host "HATA. Derleme tamamlanamadı. $($_.Exception.Message)"; throw }
finally { Stop-LocalLog }
