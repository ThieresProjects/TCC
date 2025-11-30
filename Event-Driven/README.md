# Sistema de Pedidos de Restaurante - Arquitetura Event-Driven

## 📋 Visão Geral

Este projeto implementa um sistema de gerenciamento de pedidos de restaurante utilizando **Arquitetura Event-Driven** com **RabbitMQ** para comunicação assíncrona entre serviços.

### Arquitetura

```
┌─────────────────┐
│   PedidoService  │ ──┐
└─────────────────┘   │
                      │
┌─────────────────┐   │    ┌──────────────┐
│ PagamentoService  │ ──┼───▶│   RabbitMQ   │
└─────────────────┘   │    └──────────────┘
                      │
┌─────────────────┐   │
│ ProdutoService  │ ──┘
└─────────────────┘
         │
         ▼
    ┌─────────┐
    │  MySQL  │
    └─────────┘
```

### Fluxo de Eventos

```
1. Cliente cria pedido → PedidoService
2. PedidoService → StockReservationRequestedEvent
3. ProdutoService verifica estoque:
   ✓ Sucesso → StockReservedEvent
   ✗ Falha → StockReservationFailedEvent
4. PedidoService → PagamentoRequestedEvent
5. PagamentoService processa:
   ✓ Aprovado → PaymentApprovedEvent
   ✗ Rejeitado → PagamentoRejectedEvent
6. PedidoService atualiza status do pedido
```

---

## 🚀 Guia de Instalação Rápida

### Pré-requisitos

- .NET 8.0 SDK
- Docker Desktop
- Git
- Visual Studio 2022 / VS Code / Rider

### Passo 1: Clonar/Criar Estrutura

Execute o script PowerShell fornecido (`setup-project.ps1`) ou crie manualmente:

```bash
mkdir TCC.EventDriven.EventDriven
cd TCC.EventDriven.EventDriven
```

### Passo 2: Organização de Arquivos

Copie todos os arquivos fornecidos para esta estrutura:

```
TCC.EventDriven.EventDriven/
├── docker-compose.yml
├── TCC.EventDriven.sln
├── src/
│   ├── Common/
│   │   └── TCC.EventDriven.Common/
│   │       ├── Events/
│   │       │   ├── PedidoEvents.cs
│   │       │   ├── PagamentoEvents.cs
│   │       │   └── StockEvents.cs
│   │       └── Messaging/
│   │           ├── IEventBus.cs
│   │           ├── RabbitMQEventBus.cs
│   │           └── MessagingExtensions.cs
│   ├── Shared/
│   │   └── TCC.EventDriven.Shared/
│   │       └── Database/
│   │           ├── Models/
│   │           │   ├── Cliente.cs
│   │           │   ├── Produto.cs
│   │           │   ├── Pedido.cs
│   │           │   ├── PedidoItem.cs
│   │           │   └── Pagamento.cs
│   │           └── RestaurantDbContext.cs
│   └── Services/
│       ├── PedidoService/
│       │   └── TCC.EventDriven.PedidoService/
│       │       ├── Controllers/
│       │       │   └── PedidosController.cs
│       │       ├── Consumers/
│       │       │   ├── StockReservedConsumer.cs
│       │       │   ├── StockReservationFailedConsumer.cs
│       │       │   ├── PagamentoApprovedConsumer.cs
│       │       │   └── PagamentoRejectedConsumer.cs
│       │       ├── Program.cs
│       │       ├── appsettings.json
│       │       └── Dockerfile
│       ├── PagamentoService/
│       │   └── TCC.EventDriven.PagamentoService/
│       │       ├── Controllers/
│       │       │   └── PagamentosController.cs
│       │       ├── Consumers/
│       │       │   └── PagamentoRequestedConsumer.cs
│       │       ├── Program.cs
│       │       ├── appsettings.json
│       │       └── Dockerfile
│       └── ProdutoService/
│           └── TCC.EventDriven.ProdutoService/
│               ├── Controllers/
│               │   └── ProdutosController.cs
│               ├── Consumers/
│               │   └── StockReservationConsumer.cs
│               ├── Program.cs
│               ├── appsettings.json
│               └── Dockerfile
```

### Passo 3: Instalar Dependências

```bash
# Restaurar pacotes NuGet
dotnet restore
```

### Passo 4: Subir Infraestrutura (MySQL + RabbitMQ)

```bash
# Subir apenas MySQL e RabbitMQ
docker-compose up -d mysql rabbitmq

# Verificar se estão rodando
docker ps
```

Aguarde cerca de 30 segundos para os serviços iniciarem completamente.

### Passo 5: Criar o Banco de Dados

Execute migrations em qualquer um dos serviços:

```bash
cd src/Services/PedidoService/TCC.EventDriven.PedidoService

dotnet ef migrations add InitialCreate `
--project ../../../Shared/TCC.EventDriven.Shared/TCC.EventDriven.Shared.csproj `
--startup-project .

dotnet ef database update

# Ou se preferir via Package Manager Console no Visual Studio:
Update-Database
```

### Passo 6: Executar os Serviços

**Opção A: Via Docker (Recomendado para testes)**

```bash
docker-compose up --build
```

**Opção B: Via .NET CLI (Desenvolvimento)**

Abra 3 terminais diferentes:

```bash
# Terminal 1 - ProdutoService
cd src/Services/ProdutoService/TCC.EventDriven.ProdutoService
dotnet run --urls "http://localhost:5001"

# Terminal 2 - PedidoService
cd src/Services/PedidoService/TCC.EventDriven.PedidoService
dotnet run --urls "http://localhost:5002"

# Terminal 3 - PagamentoService
cd src/Services/PagamentoService/TCC.EventDriven.PagamentoService
dotnet run --urls "http://localhost:5003"
```

---

## 🧪 Testando o Sistema

### Acessar Interfaces

- **RabbitMQ Management**: http://localhost:15672 (guest/guest)
- **PedidoService Swagger**: http://localhost:5002/swagger
- **ProdutoService Swagger**: http://localhost:5001/swagger
- **PagamentoService Swagger**: http://localhost:5003/swagger

### Teste 1: Criar um Pedido

```bash
curl -X POST http://localhost:5002/api/Pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "ClienteId": 1,
    "Itens": [
      { "ProdutoId": 1, "Quantidade": 2 },
      { "ProdutoId": 3, "Quantidade": 1 }
    ],
    "notes": "Sem cebola"
  }'
```

**Resposta esperada:**
```json
{
  "id": 1,
  "ClienteId": 1,
  "PedidoDate": "2024-10-23T10:00:00Z",
  "status": 0,
  "totalAmount": 103.80,
  "Itens": [...]
}
```

### Teste 2: Acompanhar Fluxo de Eventos

Acesse o RabbitMQ Management (http://localhost:15672) e observe:

1. Queue: `StockReservationRequestedEvent.queue`
2. Queue: `StockReservedEvent.queue`
3. Queue: `PagamentoRequestedEvent.queue`
4. Queue: `PaymentApprovedEvent.queue`

### Teste 3: Consultar Pedido

```bash
curl http://localhost:5002/api/Pedidos/1
```

Você verá o status atualizado para `Confirmed` (1) após o pagamento ser aprovado.

### Teste 4: Verificar Estoque

```bash
# Antes do pedido
curl http://localhost:5001/api/Produtos/1

# Após o pedido, o StockQuantidade deve ter diminuído
```

---

## 📊 Estrutura do Banco de Dados

### Tabelas Criadas

- **Clientes**: Clientes do restaurante
- **Produtos**: Produtos disponíveis
- **Pedidos**: Pedidos realizados
- **PedidoItens**: Itens de cada pedido
- **Pagamentos**: Pagamentos processados

### Dados de Seed

**Clientes:**
- João Silva (joao@email.com)
- Maria Santos (maria@email.com)

**Produtos:**
- Pizza Margherita (R$ 45,90) - Estoque: 50
- Pizza Calabresa (R$ 49,90) - Estoque: 40
- Refrigerante 2L (R$ 12,00) - Estoque: 100
- Batata Frita (R$ 25,00) - Estoque: 30

---

## 🔍 Pontos Importantes para o TCC

### 1. Comunicação Assíncrona

**Vantagens:**
- Serviços desacoplados
- Resiliência a falhas temporárias
- Processamento em background

**Código de Exemplo:**
```csharp
// Publicar evento
await _eventBus.PublishAsync(new PedidoCreatedEvent { ... });

// Consumir evento
_eventBus.Subscribe<PedidoCreatedEvent>(HandlePedidoCreated);
```

### 2. Idempotência

Os consumers devem processar eventos de forma idempotente (múltiplas execuções do mesmo evento não causam problemas).

### 3. Compensação de Transações

Quando o pagamento é rejeitado:
1. `PagamentoRejectedEvent` é publicado
2. `PedidoService` cancela o pedido
3. `PedidoCancelledEvent` dispara liberação de estoque

### 4. Monitoramento

**RabbitMQ Dashboard mostra:**
- Mensagens na fila
- Taxa de consumo
- Mensagens com erro (DLQ)

---

## 🐛 Troubleshooting

### Problema: "Can't connect to MySQL server"

```bash
# Verificar se MySQL está rodando
docker ps | grep mysql

# Ver logs
docker logs restaurant-mysql

# Aguardar health check
docker-compose ps
```

### Problema: "RabbitMQ connection refused"

```bash
# Verificar RabbitMQ
docker logs restaurant-rabbitmq

# Aguardar inicialização completa (30s)
```

### Problema: Migrations não aplicam

```bash
# Limpar banco e recriar
docker-compose down -v
docker-compose up -d mysql rabbitmq

# Aplicar migrations novamente
cd src/Services/PedidoService/TCC.EventDriven.PedidoService
dotnet ef database update
```

### Problema: Eventos não são processados

1. Verifique logs dos serviços
2. Acesse RabbitMQ Management
3. Veja se as filas têm mensagens acumuladas
4. Verifique se os consumers estão registrados

---

## 📈 Métricas para Análise do TCC

### Performance
```bash
# Usar k6 ou JMeter
k6 run load-test.js
```

### Complexidade
- **LOC (Lines of Code)**: ~2.500 linhas
- **Número de Projetos**: 6 (Common, Shared, 3 Services, Gateway)
- **Dependências**: RabbitMQ, MySQL, EF Core

### Escalabilidade
- Cada serviço pode escalar independentemente
- RabbitMQ distribui carga entre múltiplas instâncias

---

## 🔄 Próximos Passos para Outras Arquiteturas

### Para Monolítico:
1. Junte todos os controllers em um único projeto
2. Remova RabbitMQ
3. Use transações de banco diretas

### Para Microservices (sem eventos):
1. Mantenha serviços separados
2. Substitua eventos por chamadas HTTP síncronas
3. Use HttpClient para comunicação

---

## 📚 Referências

- [RabbitMQ Documentation](https://www.rabbitmq.com/documentation.html)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [ASP.NET Core](https://docs.microsoft.com/aspnet/core/)
- [Event-Driven Architecture Pattern](https://martinfowler.com/articles/201701-event-driven.html)

---

## 📝 Licença

Este projeto é para fins educacionais (TCC).

---

# 🎯 GUIA COMPLETO DE IMPLEMENTAÇÃO - EVENT-DRIVEN

## 📦 O QUE VOCÊ RECEBEU

Você agora tem **TODOS** os arquivos necessários organizados em artifacts. Aqui está o que fazer:

---

## 🔥 MÉTODO MAIS RÁPIDO (RECOMENDADO)

### Passo 1: Criar Estrutura Automaticamente

**Windows (PowerShell):**
```powershell
# Copie o conteúdo do artifact "Script de Setup - Criar Estrutura Completa"
# Salve como: setup-project.ps1
# Execute:
powershell -ExecutionPolicy Bypass -File setup-project.ps1
```

**Linux/Mac (Bash):**
```bash
# Copie o conteúdo do artifact "Setup Script - Bash (Linux/Mac)"
# Salve como: setup-project.sh
# Execute:
chmod +x setup-project.sh
./setup-project.sh
```

### Passo 2: Copiar Arquivos de Código

Agora copie os arquivos dos artifacts para as pastas correspondentes:

#### 2.1 Common Layer
📄 **Artifact: "Common Layer - Completa"**

Copie para:
```
src/Common/TCC.EventDriven.Common/
├── Events/
│   ├── PedidoEvents.cs
│   ├── PagamentoEvents.cs
│   └── StockEvents.cs
└── Messaging/
    ├── IEventBus.cs
    ├── RabbitMQEventBus.cs
    └── MessagingExtensions.cs
```

#### 2.2 Shared Layer
📄 **Artifact: "Shared Layer - Database e Models"**

Copie para:
```
src/Shared/TCC.EventDriven.Shared/
└── Database/
    ├── Models/
    │   ├── Cliente.cs
    │   ├── Produto.cs
    │   ├── Pedido.cs
    │   ├── PedidoItem.cs
    │   └── Pagamento.cs
    └── RestaurantDbContext.cs
```

#### 2.3 PedidoService
📄 **Artifact: "PedidoService - Completo"**

Copie para:
```
src/Services/PedidoService/TCC.EventDriven.PedidoService/
├── Controllers/
│   └── PedidosController.cs
├── Consumers/
│   ├── StockReservedConsumer.cs
│   ├── StockReservationFailedConsumer.cs
│   ├── PagamentoApprovedConsumer.cs
│   └── PagamentoRejectedConsumer.cs
├── Program.cs
└── appsettings.json
```

#### 2.4 PagamentoService
📄 **Artifact: "PagamentoService - Completo"**

Copie para:
```
src/Services/PagamentoService/TCC.EventDriven.PagamentoService/
├── Controllers/
│   └── PagamentosController.cs
├── Consumers/
│   └── PagamentoRequestedConsumer.cs
├── Program.cs
└── appsettings.json
```

#### 2.5 ProdutoService
📄 **Artifact: "ProdutoService - Completo"**

Copie para:
```
src/Services/ProdutoService/TCC.EventDriven.ProdutoService/
├── Controllers/
│   └── ProdutosController.cs
├── Consumers/
│   └── StockReservationConsumer.cs
├── Program.cs
└── appsettings.json
```

#### 2.6 Docker e Configurações
📄 **Artifact: "Docker Compose e Configurações"**

Copie para:
```
TCC.EventDriven.EventDriven/ (raiz)
├── docker-compose.yml
└── src/Services/
    ├── PedidoService/Dockerfile
    ├── PagamentoService/Dockerfile
    └── ProdutoService/Dockerfile
```

### Passo 3: Build e Verificação

```bash
cd TCC.EventDriven.EventDriven

# Restaurar pacotes
dotnet restore

# Build completo
dotnet build

# Se houver erros, verifique:
# 1. Todos os arquivos foram copiados
# 2. Namespaces estão corretos
# 3. Referências entre projetos estão corretas
```

---

## 🐳 EXECUTAR O PROJETO

### Opção 1: Docker (Mais Fácil)

```bash
# 1. Subir infraestrutura
docker-compose up -d mysql rabbitmq

# 2. Aguardar 30 segundos para inicialização

# 3. Aplicar migrations (escolha UM dos serviços)
cd src/Services/PedidoService/TCC.EventDriven.PedidoService
dotnet ef database update
cd ../../../..

# 4. Subir todos os serviços
docker-compose up --build

# Logs em tempo real:
docker-compose logs -f
```

### Opção 2: Desenvolvimento Local

```bash
# Terminal 1 - Infraestrutura
docker-compose up -d mysql rabbitmq

# Terminal 2 - ProdutoService
cd src/Services/ProdutoService/TCC.EventDriven.ProdutoService
dotnet run --urls "http://localhost:5001"

# Terminal 3 - PedidoService
cd src/Services/PedidoService/TCC.EventDriven.PedidoService
dotnet run --urls "http://localhost:5002"

# Terminal 4 - PagamentoService
cd src/Services/PagamentoService/TCC.EventDriven.PagamentoService
dotnet run --urls "http://localhost:5003"
```

---

## ✅ TESTAR SE ESTÁ FUNCIONANDO

### 1. Acessar Interfaces

- **RabbitMQ**: http://localhost:15672 (usuário: `guest`, senha: `guest`)
- **PedidoService Swagger**: http://localhost:5002/swagger
- **ProdutoService Swagger**: http://localhost:5001/swagger
- **PagamentoService Swagger**: http://localhost:5003/swagger

### 2. Teste Rápido via cURL

```bash
# Criar um pedido
curl -X POST http://localhost:5002/api/Pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "ClienteId": 1,
    "Itens": [
      { "ProdutoId": 1, "Quantidade": 2 },
      { "ProdutoId": 3, "Quantidade": 1 }
    ],
    "notes": "Teste"
  }'

# Listar pedidos
curl http://localhost:5002/api/Pedidos

# Listar produtos
curl http://localhost:5001/api/Produtos
```

### 3. Verificar Fluxo de Eventos no RabbitMQ

1. Acesse http://localhost:15672
2. Vá em **Queues**
3. Você verá as filas:
   - `PedidoCreatedEvent.queue`
   - `StockReservationRequestedEvent.queue`
   - `StockReservedEvent.queue`
   - `PagamentoRequestedEvent.queue`
   - `PaymentApprovedEvent.queue`
   - `PedidoConfirmedEvent.queue`

4. Crie um pedido e observe as mensagens sendo processadas!

---

## 📊 COLEÇÃO DE TESTES POSTMAN

📄 **Artifact: "Postman Collection - Testes"**

1. Abra o Postman
2. Import → Raw Text
3. Cole o conteúdo do artifact
4. Execute os testes na ordem

---

## 🎓 PARA ADAPTAR ÀS OUTRAS ARQUITETURAS

### MONOLÍTICO (Mais Simples)

**Mudanças:**
1. ❌ Remover: RabbitMQ, EventBus, todos os Consumers
2. ✅ Unificar: Todos os Controllers em um único projeto
3. ✅ Simplificar: Lógica síncrona direta no PedidosController

**Exemplo de PedidosController Monolítico:**
```csharp
[HttpPost]
public async Task<ActionResult<Pedido>> CreatePedido(CreatePedidoRequest request)
{
    // 1. Validar estoque (direto no banco)
    var Produtos = await _context.Produtos
        .Where(p => request.Itens.Select(i => i.ProdutoId).Contains(p.Id))
        .ToListAsync();
    
    // Verificar disponibilidade
    foreach (var item in request.Itens)
    {
        var Produto = Produtos.First(p => p.Id == item.ProdutoId);
        if (Produto.StockQuantidade < item.Quantidade)
            return BadRequest("Estoque insuficiente");
        
        Produto.StockQuantidade -= item.Quantidade;
    }
    
    // 2. Criar pedido
    var Pedido = new Pedido { /* ... */ };
    _context.Pedidos.Add(Pedido);
    
    // 3. Processar pagamento (método local ou mock)
    var Pagamento = ProcessPagamento(Pedido);
    _context.Pagamentos.Add(Pagamento);
    
    // 4. Atualizar status
    if (Pagamento.Status == PagamentoStatus.Approved)
        Pedido.Status = StatusPedido.Confirmed;
    
    // Tudo em uma transação
    await _context.SaveChangesAsync();
    
    return CreatedAtAction(nameof(GetPedido), new { id = Pedido.Id }, Pedido);
}
```

### MICROSERVICES (HTTP Síncrono)

**Mudanças:**
1. ❌ Remover: RabbitMQ e Consumers
2. ✅ Adicionar: HttpClient para comunicação entre serviços
3. ✅ Manter: Serviços separados

**Exemplo de comunicação HTTP:**
```csharp
// PedidoService chama ProdutoService
public class ProdutoServiceClient
{
    private readonly HttpClient _httpClient;
    
    public async Task<bool> ReserveStock(int PedidoId, List<PedidoItemDto> Itens)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "http://Produto-service:5001/api/Produtos/reserve",
            new { PedidoId, Itens }
        );
        
        return response.IsSuccessStatusCode;
    }
}

// No PedidosController
var stockReserved = await _ProdutoService.ReserveStock(Pedido.Id, Itens);
if (!stockReserved)
    return BadRequest("Falha ao reservar estoque");

var PagamentoApproved = await _PagamentoService.ProcessPagamento(Pedido.Id, Pedido.TotalAmount);
if (!PagamentoApproved)
{
    await _ProdutoService.ReleaseStock(Pedido.Id); // Compensação
    return BadRequest("Pagamento recusado");
}
```

---

## 🔍 PONTOS DE COMPARAÇÃO PARA O TCC

### Tabela de Comparação

| Critério | Monolítico | Microservices HTTP | Event-Driven |
|----------|------------|-------------------|--------------|
| **Complexidade Código** | ⭐ Baixa (1 projeto) | ⭐⭐ Média (3-4 projetos) | ⭐⭐⭐ Alta (+ messaging) |
| **Latência** | ⭐⭐⭐ Rápido (memória) | ⭐⭐ Médio (HTTP) | ⭐ Lento (assíncrono) |
| **Escalabilidade** | ⭐ Limitada | ⭐⭐⭐ Boa | ⭐⭐⭐ Excelente |
| **Resiliência** | ⭐ Frágil | ⭐⭐ Moderada | ⭐⭐⭐ Alta (retry automático) |
| **Manutenibilidade** | ⭐⭐ Difícil (acoplado) | ⭐⭐⭐ Boa | ⭐⭐⭐ Excelente |
| **Deployment** | ⭐⭐⭐ Simples (1 app) | ⭐⭐ Complexo (múltiplos) | ⭐ Muito complexo |
| **Debugging** | ⭐⭐⭐ Fácil | ⭐⭐ Médio | ⭐ Difícil (assíncrono) |

### Métricas para Medir

1. **Performance**
   - Tempo de resposta (p50, p95, p99)
   - Throughput (requests/segundo)
   - Uso de CPU/Memória

2. **Complexidade**
   - Linhas de código
   - Número de arquivos/projetos
   - Dependências externas

3. **Escalabilidade**
   - Teste com 10, 50, 100, 500 usuários simultâneos
   - Taxa de erro sob carga

4. **Resiliência**
   - Comportamento quando BD cai
   - Comportamento quando serviço cai
   - Recovery time

---

## 🚨 TROUBLESHOOTING COMUM

### Erro: "Can't connect to MySQL"
```bash
# Verificar status
docker ps

# Ver logs
docker logs restaurant-mysql

# Aguardar health check
docker-compose ps

# Se necessário, recriar
docker-compose down -v
docker-compose up -d mysql rabbitmq
```

### Erro: "Connection refused" (RabbitMQ)
```bash
# RabbitMQ leva ~30s para iniciar
# Aguarde e tente novamente

# Verificar logs
docker logs restaurant-rabbitmq
```

### Erro: Migrations
```bash
# Certifique-se de estar na pasta do serviço
cd src/Services/PedidoService/TCC.EventDriven.PedidoService

# Adicionar migration
dotnet ef migrations add InitialCreate

# Aplicar
dotnet ef database update
```

### Eventos não são processados
1. Verifique se RabbitMQ está rodando
2. Verifique logs dos serviços (eles imprimem quando recebem eventos)
3. Acesse RabbitMQ Management e veja se as mensagens estão nas filas
4. Verifique se os Consumers estão registrados no Program.cs

---

## 📝 CHECKLIST FINAL

Antes de começar os outros projetos, certifique-se:

- [ ] Todos os 3 serviços iniciam sem erros
- [ ] MySQL está acessível
- [ ] RabbitMQ Management abre no navegador
- [ ] Consegue criar um pedido via Swagger
- [ ] Pedido passa pelos status: Pending → Confirmed
- [ ] Estoque diminui após pedido
- [ ] Pagamento é criado
- [ ] Eventos aparecem no RabbitMQ
- [ ] Logs mostram processamento dos eventos

---

## 🎯 RESUMO PARA ECONOMIZAR TEMPO

**O que você TEM:**
- ✅ Código completo e funcional
- ✅ Docker pronto para usar
- ✅ Testes Postman
- ✅ Scripts de setup

**O que você PRECISA FAZER:**
1. Executar script de setup (5 min)
2. Copiar arquivos para pastas corretas (10 min)
3. `docker-compose up` (2 min)
4. Testar e documentar (30 min)
5. Adaptar para Monolítico (4 horas)
6. Adaptar para Microservices HTTP (6 horas)
7. Comparar e analisar (2 dias)
8. Escrever TCC (1 semana)

**Tempo total estimado:** 3 semanas (sobrando 1 semana de folga!)

---

## 💡 DICAS FINAIS

1. **Use Git desde o início**: Commit a cada etapa
2. **Documente enquanto desenvolve**: Tire prints, anote dificuldades
3. **Teste incrementalmente**: Não espere ter tudo pronto
4. **Peça ajuda quando travar**: StackOverflow, ChatGPT, Claude
5. **Foque no funcionamento**: Perfeição é inimiga do bom

**Boa sorte no seu TCC! 🚀**