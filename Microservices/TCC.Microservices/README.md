# TCC - ComparaÃ§Ã£o de PadrÃµes Arquiteturais: Microservices

## Estrutura do Projeto

### MicroserviÃ§os
- **ClienteService** (Porta 5001): Gerenciamento de clientes
- **ProdutoService** (Porta 5002): Gerenciamento de produtos e estoque
- **PedidoService** (Porta 5003): Gerenciamento de pedidos e itens
- **PagamentoService** (Porta 5004): Processamento de pagamentos
- **ApiGateway** (Porta 5000): Gateway de entrada para todos os serviÃ§os

### Bancos de Dados
Cada microserviÃ§o possui seu prÃ³prio banco de dados SQL Server:
- ClienteDB
- ProdutoDB
- PedidoDB
- PagamentoDB

## Como Executar

### Desenvolvimento Local
1. Certifique-se de ter o .NET 8 SDK instalado
2. Configure a string de conexÃ£o em cada appsettings.json
3. Execute as migrations: `dotnet ef database update` em cada serviÃ§o
4. Execute cada serviÃ§o individualmente

### Com Docker
```bash
docker-compose up --build
```

## Endpoints Principais

### API Gateway (http://localhost:5000)
- GET /api/clientes
- POST /api/clientes
- GET /api/produtos
- POST /api/produtos
- POST /api/pedidos
- GET /api/pedidos/{id}

## Testes
```bash
dotnet test
```

## Migrations
Para criar/atualizar o banco de dados de cada serviço:
```bash
cd src/[NomeDoServiço]
dotnet ef migrations add InitialCreate
dotnet ef database update
```
