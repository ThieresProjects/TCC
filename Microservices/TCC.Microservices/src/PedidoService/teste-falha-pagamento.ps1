# teste-falha-pagamento.ps1
 $total = 100
 $aprovados = 0
 $recusados = 0
 $erros = 0
 for ($i = 1; $i -le $total; $i++) {
  $pedido = @{
  clienteId = 1
  tipoPagamento = 2
  itens = @(@{ produtoId = 1; quantidade = 1 })
  } | ConvertTo-Json -Depth 5

  try {
  $response = Invoke-RestMethod -Uri "https://localhost:7099/api/pedidos" `
  -Method POST `
  -ContentType "application/json" `
  -Body $pedido `

  if ($response.data.status -eq 1 -or $response.data.status -eq 2) { $aprovados++ }
  elseif ($response.data.status -eq 5) { $recusados++ }
  } catch {
  $erros++
  }

  Write-Progress -Activity "Testando falhas de pagamento" `
  -Status "$i de $total" -PercentComplete (($i / $total) * 100)
 }
 Write-Host "`n=== RESULTADOS ===" -ForegroundColor Cyan
 Write-Host "Aprovados: $aprovados ($([math]::Round(($aprovados/$total)*100, 2))%)" -ForegroundColor Green
 Write-Host "Recusados: $recusados ($([math]::Round(($recusados/$total)*100, 2))%)" -ForegroundColor Yellow
 Write-Host "Erros: $erros" -ForegroundColor Red