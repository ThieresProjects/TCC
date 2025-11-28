# Sistema de Pedidos - Arquitetura Monolítica

## Descrição
Projeto TCC - Implementação de sistema de pedidos utilizando arquitetura monolítica com ASP.NET Core.

## Estrutura do Projeto

\\\
SistemaPedidos.Monolitico/
│
├── Domain/                      # Camada de Domínio
│   ├── Entities/               # Entidades do domínio
│   ├── Enums/                  # Enumerações
│   └── Interfaces/             # Contratos de repositórios
│
├── Infrastructure/             # Camada de Infraestrutura
│   ├── Data/                   # DbContext
│   └── Repositories/           # Implementações dos repositórios
│
├── Application/                # Camada de Aplicação
│   ├── Services/               # Lógica de negócio
│   └── DTOs/                   # Objetos de transferência
│
└── Controllers/                # Camada de Apresentação
    └── API Controllers
\\\

## Tecnologias
- .NET 8.0
- Entity Framework Core
- SQL Server
- Swagger/OpenAPI
- xUnit (testes)

## Configuração

### 1. String de Conexão
Edite o arquivo \ppsettings.json\ e configure a string de conexão:

\\\json
"ConnectionStrings": {
  "DefaultConnection": "Server=SEU_SERVIDOR;Database=TCC_Monolitico;User Id=SEU_USUARIO;Password=SUA_SENHA;TrustServerCertificate=True"
}
\\\

### 2. Criar Banco de Dados
Execute os comandos no diretório do projeto:

\\\ash
dotnet ef migrations add InitialCreate
dotnet ef database update
\\\

### 3. Executar o Projeto
\\\ash
dotnet run
\\\

Acesse: https://localhost:7000/swagger

## Endpoints Principais

### Clientes
- GET /api/clientes - Listar todos
- GET /api/clientes/{id} - Buscar por ID
- POST /api/clientes - Criar novo

### Produtos
- GET /api/produtos - Listar todos
- GET /api/produtos/disponiveis - Listar disponíveis
- GET /api/produtos/{id} - Buscar por ID
- POST /api/produtos - Criar novo

### Pedidos
- GET /api/pedidos - Listar todos
- GET /api/pedidos/{id} - Buscar por ID
- GET /api/pedidos?clienteId={id} - Listar por cliente
- POST /api/pedidos - Criar novo pedido

## Exemplo de Requisição - Criar Pedido

\\\json
POST /api/pedidos
{
  "clienteId": 1,
  "itens": [
    {
      "produtoId": 1,
      "quantidade": 2
    },
    {
      "produtoId": 2,
      "quantidade": 1
    }
  ],
  "observacoes": "Entrega urgente",
  "tipoPagamento": 2
}
\\\

## Fluxo de Negócio

1. **Cliente seleciona produtos**
2. **Sistema valida estoque**
3. **Cria pedido**
4. **Processa pagamento** (simulado com 70% sucesso)
5. **Atualiza estoque**
6. **Retorna confirmação**

## Testes

Execute os testes com:
\\\ash
dotnet test
\\\

## Casos de Teste Implementados

### Teste 1: Criação de Pedido Simples
- Cenário: 1 cliente, 1 pedido, 3 produtos
- Validação: Transação única, tempo de resposta

### Teste 2: Estoque Insuficiente
- Cenário: Tentar comprar mais que o disponível
- Validação: Exceção lançada corretamente

### Teste 3: Cliente Inválido
- Cenário: Pedido com cliente inexistente
- Validação: Validação de integridade

### Teste 4: Falha no Pagamento
- Cenário: 30% de falhas simuladas
- Validação: Rollback de estoque

## Métricas para TCC

### Vantagens da Arquitetura Monolítica:
- ✅ Transações ACID nativas
- ✅ Comunicação in-process (sem latência de rede)
- ✅ Queries com JOINs eficientes
- ✅ Deploy simplificado
- ✅ Debugging mais fácil

### Desvantagens:
- ❌ Escalabilidade vertical limitada
- ❌ Deploy de toda aplicação para qualquer mudança
- ❌ Acoplamento entre componentes
- ❌ Tecnologia única para todo stack

## CI/CD

Pipeline configurado no GitHub Actions:
- Build automático
- Execução de testes
- Publicação de artefatos

## Autor
Projeto desenvolvido para TCC - Comparação de Arquiteturas

## Licença
MIT
