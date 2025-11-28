# Script para criar e aplicar migrations em todos os microserviços
Write-Host "=== Criando Migrations para todos os serviços ===" -ForegroundColor Green

$services = @("ClienteService", "ProdutoService", "PedidoService", "PagamentoService")

foreach ($service in $services) {
    Write-Host "
Processando $service..." -ForegroundColor Cyan
    
    Set-Location "src/$service"
    
    # Remover migrations antigas se existirem
    if (Test-Path "Migrations") {
        Remove-Item -Recurse -Force "Migrations"
    }
    
    # Criar nova migration
    dotnet ef migrations add InitialCreate
    
    # Aplicar migration ao banco
    dotnet ef database update
    
    Set-Location "../.."
    
    Write-Host "$service: ✓ Migration criada e aplicada" -ForegroundColor Green
}

Write-Host "
=== Todas as migrations foram aplicadas com sucesso! ===" -ForegroundColor Green
