# Script para criar estrutura de Microservices - TCC
# Execute este script no diretório raiz onde deseja criar o projeto

Write-Host "=== Criando estrutura do projeto Microservices ===" -ForegroundColor Green

# Criar diretório raiz
$rootDir = "TCC.Microservices"
New-Item -ItemType Directory -Force -Path $rootDir
Set-Location $rootDir

# Criar solution
dotnet new sln -n TCC.Microservices

Write-Host "`n=== Criando Microserviço: ClienteService ===" -ForegroundColor Cyan
dotnet new webapi -n ClienteService -o "src/ClienteService" --framework net8.0
dotnet sln add "src/ClienteService/ClienteService.csproj"

Write-Host "`n=== Criando Microserviço: ProdutoService ===" -ForegroundColor Cyan
dotnet new webapi -n ProdutoService -o "src/ProdutoService" --framework net8.0
dotnet sln add "src/ProdutoService/ProdutoService.csproj"

Write-Host "`n=== Criando Microserviço: PedidoService ===" -ForegroundColor Cyan
dotnet new webapi -n PedidoService -o "src/PedidoService" --framework net8.0
dotnet sln add "src/PedidoService/PedidoService.csproj"

Write-Host "`n=== Criando Microserviço: PagamentoService ===" -ForegroundColor Cyan
dotnet new webapi -n PagamentoService -o "src/PagamentoService" --framework net8.0
dotnet sln add "src/PagamentoService/PagamentoService.csproj"

Write-Host "`n=== Criando API Gateway ===" -ForegroundColor Cyan
dotnet new webapi -n ApiGateway -o "src/ApiGateway" --framework net8.0
dotnet sln add "src/ApiGateway/ApiGateway.csproj"

Write-Host "`n=== Criando projeto de Shared/Common ===" -ForegroundColor Cyan
dotnet new classlib -n Shared -o "src/Shared" --framework net8.0
dotnet sln add "src/Shared/Shared.csproj"

# Criar estrutura de pastas para cada microserviço
$services = @("ClienteService", "ProdutoService", "PedidoService", "PagamentoService")

foreach ($service in $services) {
    Write-Host "`n=== Criando estrutura de pastas para $service ===" -ForegroundColor Yellow
    
    $servicePath = "src/$service"
    
    # Camadas
    New-Item -ItemType Directory -Force -Path "$servicePath/Models"
    New-Item -ItemType Directory -Force -Path "$servicePath/DTOs"
    New-Item -ItemType Directory -Force -Path "$servicePath/Data"
    New-Item -ItemType Directory -Force -Path "$servicePath/Repositories"
    New-Item -ItemType Directory -Force -Path "$servicePath/Services"
    New-Item -ItemType Directory -Force -Path "$servicePath/Interfaces"
    New-Item -ItemType Directory -Force -Path "$servicePath/Configurations"
}

# Estrutura do Shared
Write-Host "`n=== Criando estrutura do Shared ===" -ForegroundColor Yellow
New-Item -ItemType Directory -Force -Path "src/Shared/Enums"
New-Item -ItemType Directory -Force -Path "src/Shared/DTOs"
New-Item -ItemType Directory -Force -Path "src/Shared/Interfaces"
New-Item -ItemType Directory -Force -Path "src/Shared/Helpers"

# Criar projeto de testes
Write-Host "`n=== Criando projeto de testes ===" -ForegroundColor Cyan
dotnet new xunit -n TCC.Microservices.Tests -o "tests/TCC.Microservices.Tests" --framework net8.0
dotnet sln add "tests/TCC.Microservices.Tests/TCC.Microservices.Tests.csproj"

# Adicionar pacotes NuGet necessários
Write-Host "`n=== Instalando pacotes NuGet ===" -ForegroundColor Green

$services = @("ClienteService", "ProdutoService", "PedidoService", "PagamentoService")

foreach ($service in $services) {
    Write-Host "Instalando pacotes para $service..." -ForegroundColor Yellow
    Set-Location "src/$service"
    
    # Entity Framework Core e SQL Server
    dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
    dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
    dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
    dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
    
    # AutoMapper
    dotnet add package AutoMapper --version 13.0.1
    dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 13.0.1
    
    # Swagger
    dotnet add package Swashbuckle.AspNetCore --version 6.5.0
    
    # HTTP Client
    dotnet add package Microsoft.Extensions.Http.Polly --version 8.0.0
    
    # Referência ao projeto Shared
    dotnet add reference "../Shared/Shared.csproj"
    
    Set-Location "../.."
}

# Pacotes para API Gateway
Write-Host "Instalando pacotes para ApiGateway..." -ForegroundColor Yellow
Set-Location "src/ApiGateway"
dotnet add package Ocelot --version 23.2.0
dotnet add package Microsoft.Extensions.Http.Polly --version 8.0.0
dotnet add reference "../Shared/Shared.csproj"
Set-Location "../.."

# Pacotes para Testes
Write-Host "Instalando pacotes para Testes..." -ForegroundColor Yellow
Set-Location "tests/TCC.Microservices.Tests"
dotnet add package Moq --version 4.20.70
dotnet add package FluentAssertions --version 6.12.0
dotnet add package Microsoft.AspNetCore.Mvc.Testing --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.0
Set-Location "../.."

# Criar arquivos de configuração
Write-Host "`n=== Criando arquivos de configuração ===" -ForegroundColor Green

# Docker Compose
@"
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=TCC@2024Strong!
    ports:
      - "1433:1433"
    volumes:
      - sqldata:/var/opt/mssql

  cliente-service:
    build:
      context: .
      dockerfile: src/ClienteService/Dockerfile
    ports:
      - "5001:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=ClienteDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True
    depends_on:
      - sqlserver

  produto-service:
    build:
      context: .
      dockerfile: src/ProdutoService/Dockerfile
    ports:
      - "5002:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=ProdutoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True
    depends_on:
      - sqlserver

  pedido-service:
    build:
      context: .
      dockerfile: src/PedidoService/Dockerfile
    ports:
      - "5003:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=PedidoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True
      - Services__ProdutoService=http://produto-service:8080
      - Services__PagamentoService=http://pagamento-service:8080
    depends_on:
      - sqlserver
      - produto-service
      - pagamento-service

  pagamento-service:
    build:
      context: .
      dockerfile: src/PagamentoService/Dockerfile
    ports:
      - "5004:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=PagamentoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True
    depends_on:
      - sqlserver

  api-gateway:
    build:
      context: .
      dockerfile: src/ApiGateway/Dockerfile
    ports:
      - "5000:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
    depends_on:
      - cliente-service
      - produto-service
      - pedido-service
      - pagamento-service

volumes:
  sqldata:
"@ | Out-File -FilePath "docker-compose.yml" -Encoding UTF8

# GitHub Actions
New-Item -ItemType Directory -Force -Path ".github/workflows"
@"
name: CI/CD Pipeline

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore --configuration Release
    
    - name: Run Tests
      run: dotnet test --no-build --configuration Release --verbosity normal --collect:"XPlat Code Coverage"
    
    - name: Code Coverage Report
      uses: codecov/codecov-action@v3
      with:
        files: ./tests/TCC.Microservices.Tests/coverage.cobertura.xml
        fail_ci_if_error: true
"@ | Out-File -FilePath ".github/workflows/ci-cd.yml" -Encoding UTF8

# README
@"
# TCC - Comparação de Padrões Arquiteturais: Microservices

## Estrutura do Projeto

### Microserviços
- **ClienteService** (Porta 5001): Gerenciamento de clientes
- **ProdutoService** (Porta 5002): Gerenciamento de produtos e estoque
- **PedidoService** (Porta 5003): Gerenciamento de pedidos e itens
- **PagamentoService** (Porta 5004): Processamento de pagamentos
- **ApiGateway** (Porta 5000): Gateway de entrada para todos os serviços

### Bancos de Dados
Cada microserviço possui seu próprio banco de dados SQL Server:
- ClienteDB
- ProdutoDB
- PedidoDB
- PagamentoDB

## Como Executar

### Desenvolvimento Local
1. Certifique-se de ter o .NET 8 SDK instalado
2. Configure a string de conexão em cada appsettings.json
3. Execute as migrations: ``dotnet ef database update`` em cada serviço
4. Execute cada serviço individualmente

### Com Docker
``````bash
docker-compose up --build
``````

## Endpoints Principais

### API Gateway (http://localhost:5000)
- GET /api/clientes
- POST /api/clientes
- GET /api/produtos
- POST /api/produtos
- POST /api/pedidos
- GET /api/pedidos/{id}

## Testes
``````bash
dotnet test
``````

## Migrations
Para criar/atualizar o banco de dados de cada serviço:
``````bash
cd src/[NomeDoServiço]
dotnet ef migrations add InitialCreate
dotnet ef database update
``````
"@ | Out-File -FilePath "README.md" -Encoding UTF8

Write-Host "`n=== ✓ Estrutura criada com sucesso! ===" -ForegroundColor Green
Write-Host "`nPróximos passos:" -ForegroundColor Yellow
Write-Host "1. Execute o script de código que será fornecido a seguir" -ForegroundColor White
Write-Host "2. Configure as strings de conexão nos appsettings.json" -ForegroundColor White
Write-Host "3. Execute as migrations: dotnet ef database update em cada serviço" -ForegroundColor White
Write-Host "4. Execute: dotnet build para verificar se tudo está correto" -ForegroundColor White
Write-Host "`nLocalização: $(Get-Location)" -ForegroundColor Cyan

# Criar estrutura de pastas para cada microserviço
$services = @("ClienteService", "ProdutoService", "PedidoService", "PagamentoService")

foreach ($service in $services) {
    Write-Host "`n=== Criando estrutura de pastas para $service ===" -ForegroundColor Yellow
    
    $servicePath = "src/$service"
    
    # Camadas
    New-Item -ItemType Directory -Force -Path "$servicePath/Models"
    New-Item -ItemType Directory -Force -Path "$servicePath/DTOs"
    New-Item -ItemType Directory -Force -Path "$servicePath/Data"
    New-Item -ItemType Directory -Force -Path "$servicePath/Repositories"
    New-Item -ItemType Directory -Force -Path "$servicePath/Services"
    New-Item -ItemType Directory -Force -Path "$servicePath/Controllers"
    New-Item -ItemType Directory -Force -Path "$servicePath/Interfaces"
    New-Item -ItemType Directory -Force -Path "$servicePath/Configurations"
}

# Estrutura do Shared
Write-Host "`n=== Criando estrutura do Shared ===" -ForegroundColor Yellow
New-Item -ItemType Directory -Force -Path "src/Shared/Enums"
New-Item -ItemType Directory -Force -Path "src/Shared/DTOs"
New-Item -ItemType Directory -Force -Path "src/Shared/Interfaces"
New-Item -ItemType Directory -Force -Path "src/Shared/Helpers"

# Criar projeto de testes
Write-Host "`n=== Criando projeto de testes ===" -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path "tests"
Set-Location "tests"
dotnet new xunit -n TCC.Microservices.Tests --framework net8.0
Set-Location ".."
dotnet sln add "tests/TCC.Microservices.Tests/TCC.Microservices.Tests.csproj"

# Adicionar pacotes NuGet necessários
Write-Host "`n=== Instalando pacotes NuGet ===" -ForegroundColor Green

$services = @("ClienteService", "ProdutoService", "PedidoService", "PagamentoService")

foreach ($service in $services) {
    Write-Host "Instalando pacotes para $service..." -ForegroundColor Yellow
    Set-Location "src/$service"
    
    # Entity Framework Core e SQL Server
    dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
    dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
    dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
    dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
    
    # AutoMapper
    dotnet add package AutoMapper --version 13.0.1
    dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 13.0.1
    
    # Swagger
    dotnet add package Swashbuckle.AspNetCore --version 6.5.0
    
    # HTTP Client
    dotnet add package Microsoft.Extensions.Http.Polly --version 8.0.0
    
    # Referência ao projeto Shared
    dotnet add reference "../../Shared/Shared.csproj"
    
    Set-Location "../.."
}

# Pacotes para API Gateway
Write-Host "Instalando pacotes para ApiGateway..." -ForegroundColor Yellow
Set-Location "src/ApiGateway"
dotnet add package Ocelot --version 23.2.0
dotnet add package Microsoft.Extensions.Http.Polly --version 8.0.0
dotnet add reference "../Shared/Shared.csproj"
Set-Location "../.."

# Pacotes para Testes
Write-Host "Instalando pacotes para Testes..." -ForegroundColor Yellow
Set-Location "tests/TCC.Microservices.Tests"
dotnet add package Moq --version 4.20.70
dotnet add package FluentAssertions --version 6.12.0
dotnet add package Microsoft.AspNetCore.Mvc.Testing --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.0
Set-Location "../.."

# Criar arquivos de configuração
Write-Host "`n=== Criando arquivos de configuração ===" -ForegroundColor Green

# Docker Compose
@'
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=TCC@2024Strong!
    ports:
      - "1433:1433"
    volumes:
      - sqldata:/var/opt/mssql

  cliente-service:
    build:
      context: .
      dockerfile: src/ClienteService/Dockerfile
    ports:
      - "5001:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=ClienteDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True
    depends_on:
      - sqlserver

  produto-service:
    build:
      context: .
      dockerfile: src/ProdutoService/Dockerfile
    ports:
      - "5002:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=ProdutoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True
    depends_on:
      - sqlserver

  pedido-service:
    build:
      context: .
      dockerfile: src/PedidoService/Dockerfile
    ports:
      - "5003:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=PedidoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True
      - Services__ProdutoService=http://produto-service:8080
      - Services__PagamentoService=http://pagamento-service:8080
    depends_on:
      - sqlserver
      - produto-service
      - pagamento-service

  pagamento-service:
    build:
      context: .
      dockerfile: src/PagamentoService/Dockerfile
    ports:
      - "5004:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=PagamentoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True
    depends_on:
      - sqlserver

  api-gateway:
    build:
      context: .
      dockerfile: src/ApiGateway/Dockerfile
    ports:
      - "5000:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
    depends_on:
      - cliente-service
      - produto-service
      - pedido-service
      - pagamento-service

volumes:
  sqldata:
'@ | Out-File -FilePath "docker-compose.yml" -Encoding UTF8

# GitHub Actions
New-Item -ItemType Directory -Force -Path ".github/workflows"
@'
name: CI/CD Pipeline

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore --configuration Release
    
    - name: Run Tests
      run: dotnet test --no-build --configuration Release --verbosity normal --collect:"XPlat Code Coverage"
    
    - name: Code Coverage Report
      uses: codecov/codecov-action@v3
      with:
        files: ./tests/TCC.Microservices.Tests/coverage.cobertura.xml
        fail_ci_if_error: true
'@ | Out-File -FilePath ".github/workflows/ci-cd.yml" -Encoding UTF8

# README
@'
# TCC - Comparação de Padrões Arquiteturais: Microservices

## Estrutura do Projeto

### Microserviços
- **ClienteService** (Porta 5001): Gerenciamento de clientes
- **ProdutoService** (Porta 5002): Gerenciamento de produtos e estoque
- **PedidoService** (Porta 5003): Gerenciamento de pedidos e itens
- **PagamentoService** (Porta 5004): Processamento de pagamentos
- **ApiGateway** (Porta 5000): Gateway de entrada para todos os serviços

### Bancos de Dados
Cada microserviço possui seu próprio banco de dados SQL Server:
- ClienteDB
- ProdutoDB
- PedidoDB
- PagamentoDB

## Como Executar

### Desenvolvimento Local
1. Certifique-se de ter o .NET 8 SDK instalado
2. Configure a string de conexão em cada appsettings.json
3. Execute as migrations: `dotnet ef database update` em cada serviço
4. Execute cada serviço individualmente

### Com Docker
``````bash
docker-compose up --build
``````

## Endpoints Principais

### API Gateway (http://localhost:5000)
- GET /api/clientes
- POST /api/clientes
- GET /api/produtos
- POST /api/produtos
- POST /api/pedidos
- GET /api/pedidos/{id}

## Testes
``````bash
dotnet test
``````

## Migrations
Para criar/atualizar o banco de dados de cada serviço:
``````bash
cd src/[NomeDoServiço]
dotnet ef migrations add InitialCreate
dotnet ef database update
``````
'@ | Out-File -FilePath "README.md" -Encoding UTF8

Write-Host "`n=== ✓ Estrutura criada com sucesso! ===" -ForegroundColor Green
Write-Host "`nPróximos passos:" -ForegroundColor Yellow
Write-Host "1. Execute o script de código que será fornecido a seguir"
Write-Host "2. Configure as strings de conexão nos appsettings.json"
Write-Host "3. Execute as migrations: dotnet ef database update em cada serviço"
Write-Host "4. Execute: dotnet build para verificar se tudo está correto"
Write-Host "`nLocalização: $(Get-Location)" -ForegroundColor Cyan