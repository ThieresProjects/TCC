# teste-carga.ps1

$jobs = @()
$totalRequests = 100

Write-Host "Iniciando teste de carga com $totalRequests requisições..." -ForegroundColor Green
$startTime = Get-Date

for ($i = 1; $i -le $totalRequests; $i++) {
    $jobs += Start-Job -ScriptBlock {
        $pedido = @{
            clienteId = 1
            tipoPagamento = 2
            itens = @(
                @{ produtoId = 1; quantidade = 1 }
            )
        } | ConvertTo-Json -Depth 5

        try {
            Invoke-RestMethod -Uri "https://localhost:7099/api/pedidos" `
                -Method POST `
                -ContentType "application/json" `
                -Body $pedido `
                -TimeoutSec 30
            return "SUCCESS"
        } catch {
            return "ERROR"
        }
    }
}

Write-Host "Aguardando conclusão dos jobs..." -ForegroundColor Yellow
$results = $jobs | Wait-Job | Receive-Job

$endTime = Get-Date
$duration = ($endTime - $startTime).TotalSeconds

$sucessos = ($results | Where-Object { $_ -eq "SUCCESS" }).Count
$erros = ($results | Where-Object { $_ -eq "ERROR" }).Count

Write-Host "`n=== RESULTADOS ===" -ForegroundColor Cyan
Write-Host "Total de requisições: $totalRequests" -ForegroundColor White
Write-Host "Sucessos: $sucessos" -ForegroundColor Green
Write-Host "Erros: $erros" -ForegroundColor Red
Write-Host "Tempo total: $([math]::Round($duration, 2)) segundos" -ForegroundColor White
Write-Host "Throughput: $([math]::Round($totalRequests / $duration, 2)) req/s" -ForegroundColor Yellow

$jobs | Remove-Job