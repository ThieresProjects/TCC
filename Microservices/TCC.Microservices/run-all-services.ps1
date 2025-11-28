# Script para executar todos os microserviços simultaneamente
Write-Host "=== Iniciando todos os microserviços ===" -ForegroundColor Green

# Array para armazenar os processos
$jobs = @()

# Função para iniciar um serviço
function Start-Service {
    param(
        [string]$ServiceName,
        [string]$Port
    )
    
    Write-Host "Iniciando $ServiceName na porta $Port..." -ForegroundColor Cyan
    
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd src/$ServiceName; dotnet run --urls=http://localhost:$Port" -PassThru
}

# Iniciar cada serviço
$jobs += Start-Service -ServiceName "ClienteService" -Port "5001"
Start-Sleep -Seconds 3

$jobs += Start-Service -ServiceName "ProdutoService" -Port "5002"
Start-Sleep -Seconds 3

$jobs += Start-Service -ServiceName "PagamentoService" -Port "5004"
Start-Sleep -Seconds 3

$jobs += Start-Service -ServiceName "PedidoService" -Port "5003"
Start-Sleep -Seconds 3

$jobs += Start-Service -ServiceName "ApiGateway" -Port "5000"

Write-Host "
=== Todos os serviços foram iniciados! ===" -ForegroundColor Green
Write-Host "
Serviços disponíveis:" -ForegroundColor Yellow
Write-Host "- API Gateway: http://localhost:5000/swagger" -ForegroundColor White
Write-Host "- Cliente Service: http://localhost:5001/swagger" -ForegroundColor White
Write-Host "- Produto Service: http://localhost:5002/swagger" -ForegroundColor White
Write-Host "- Pedido Service: http://localhost:5003/swagger" -ForegroundColor White
Write-Host "- Pagamento Service: http://localhost:5004/swagger" -ForegroundColor White
Write-Host "
Pressione qualquer tecla para encerrar todos os serviços..." -ForegroundColor Yellow

$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

Write-Host "
Encerrando serviços..." -ForegroundColor Red
foreach ($job in $jobs) {
    Stop-Process -Id $job.Id -Force
}
