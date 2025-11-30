# teste-falha-pagamento.ps1
 $total = 100
 $aprovados = 0
 $recusados = 0
 $erros = 0
 for ($i = 1; $i -le $total; $i++) {
      $pedido = @{
          ClienteId = 1
          Observacoes = "teste"
          Itens = @(@{ ProdutoId = 1; Quantidade = 1 })
          } | ConvertTo-Json -Depth 5

  try {
              $response = Invoke-RestMethod -Uri "http://localhost:5216/api/Pedidos" `
              -Method POST `
              -ContentType "application/json" `
              -Body $pedido `

  if ($response.status -eq 1) { $aprovados++ }
  elseif ($response.status -eq 5) { $recusados++ }
  else{$erros++}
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

              if ($response.status -eq 1) { Write-Host "aprovado" }
              elseif ($response.status -eq 5) { Write-Host "reprovado" }
              else {Write-Host $response}
              } catch {
                Write-Host "erro: $($_.Exception.Message)"
              }

              




