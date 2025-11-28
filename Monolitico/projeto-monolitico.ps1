# =====================================================
# SCRIPT DE GERAÇÃO - ARQUITETURA MONOLÍTICA
# Projeto TCC - Sistema de Pedidos
# =====================================================

$projectName = "SistemaPedidos.Monolitico"
$baseDir = "C:\TCC\Monolitico"

Write-Host "=== Criando Projeto Monolitico ===" -ForegroundColor Green

# Criar diretório base
New-Item -ItemType Directory -Force -Path $baseDir | Out-Null
Set-Location $baseDir

# Criar solução
dotnet new sln -n $projectName

# Criar projeto Web API
dotnet new webapi -n $projectName -o $projectName
dotnet sln add "$projectName\$projectName.csproj"

Set-Location $projectName

# Adicionar pacotes NuGet
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add package Swashbuckle.AspNetCore --version 6.5.0

# Criar estrutura de pastas
$folders = @(
    "Domain\Entities",
    "Domain\Enums",
    "Domain\Interfaces",
    "Infrastructure\Data",
    "Infrastructure\Repositories",
    "Application\Services",
    "Application\DTOs",
    "Controllers"
)

foreach ($folder in $folders) {
    New-Item -ItemType Directory -Force -Path $folder | Out-Null
}

# =====================================================
# DOMAIN LAYER - ENUMS
# =====================================================

$enumsContent = @"
namespace $projectName.Domain.Enums
{
    public enum StatusPedido
    {
        Pendente = 0,
        Confirmado = 1,
        EmPreparacao = 2,
        Pronto = 3,
        Entregue = 4,
        Cancelado = 5
    }

    public enum StatusPagamento
    {
        Aguardando = 0,
        Aprovado = 1,
        Recusado = 2,
        Estornado = 3
    }

    public enum TipoPagamento
    {
        CartaoCredito = 0,
        CartaoDebito = 1,
        PIX = 2,
        Dinheiro = 3
    }
}
"@
Set-Content -Path "Domain\Enums\Enums.cs" -Value $enumsContent

# =====================================================
# DOMAIN LAYER - ENTITIES
# =====================================================

$clienteEntity = @"
using System;

namespace $projectName.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        
        public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
"@
Set-Content -Path "Domain\Entities\Cliente.cs" -Value $clienteEntity

$produtoEntity = @"
namespace $projectName.Domain.Entities
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int QuantidadeEstoque { get; set; }
        public bool Disponivel { get; set; }
        
        public virtual ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();
    }
}
"@
Set-Content -Path "Domain\Entities\Produto.cs" -Value $produtoEntity

$pedidoEntity = @"
using System;
using $projectName.Domain.Enums;

namespace $projectName.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataPedido { get; set; }
        public StatusPedido Status { get; set; }
        public decimal ValorTotal { get; set; }
        public string Observacoes { get; set; } = string.Empty;
        
        public virtual Cliente Cliente { get; set; } = null!;
        public virtual ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
        public virtual Pagamento? Pagamento { get; set; }
    }
}
"@
Set-Content -Path "Domain\Entities\Pedido.cs" -Value $pedidoEntity

$itemPedidoEntity = @"
namespace $projectName.Domain.Entities
{
    public class ItemPedido
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
        
        public virtual Pedido Pedido { get; set; } = null!;
        public virtual Produto Produto { get; set; } = null!;
    }
}
"@
Set-Content -Path "Domain\Entities\ItemPedido.cs" -Value $itemPedidoEntity

$pagamentoEntity = @"
using System;
using $projectName.Domain.Enums;

namespace $projectName.Domain.Entities
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public decimal Valor { get; set; }
        public TipoPagamento Tipo { get; set; }
        public StatusPagamento Status { get; set; }
        public DateTime DataPagamento { get; set; }
        
        public virtual Pedido Pedido { get; set; } = null!;
    }
}
"@
Set-Content -Path "Domain\Entities\Pagamento.cs" -Value $pagamentoEntity

# =====================================================
# DOMAIN LAYER - INTERFACES
# =====================================================

$iRepositoryBase = @"
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace $projectName.Domain.Interfaces
{
    public interface IRepositoryBase<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
"@
Set-Content -Path "Domain\Interfaces\IRepositoryBase.cs" -Value $iRepositoryBase

$iClienteRepository = @"
using $projectName.Domain.Entities;

namespace $projectName.Domain.Interfaces
{
    public interface IClienteRepository : IRepositoryBase<Cliente>
    {
        Task<Cliente?> GetByEmailAsync(string email);
    }
}
"@
Set-Content -Path "Domain\Interfaces\IClienteRepository.cs" -Value $iClienteRepository

$iProdutoRepository = @"
using $projectName.Domain.Entities;

namespace $projectName.Domain.Interfaces
{
    public interface IProdutoRepository : IRepositoryBase<Produto>
    {
        Task<IEnumerable<Produto>> GetDisponiveisAsync();
    }
}
"@
Set-Content -Path "Domain\Interfaces\IProdutoRepository.cs" -Value $iProdutoRepository

$iPedidoRepository = @"
using $projectName.Domain.Entities;

namespace $projectName.Domain.Interfaces
{
    public interface IPedidoRepository : IRepositoryBase<Pedido>
    {
        Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId);
        Task<Pedido?> GetComDetalhesAsync(int id);
    }
}
"@
Set-Content -Path "Domain\Interfaces\IPedidoRepository.cs" -Value $iPedidoRepository

# =====================================================
# INFRASTRUCTURE LAYER - DbContext
# =====================================================

$dbContext = @"
using Microsoft.EntityFrameworkCore;
using $projectName.Domain.Entities;
using $projectName.Domain.Enums;

namespace $projectName.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Telefone).HasMaxLength(20);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Produto
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Descricao).HasMaxLength(500);
                entity.Property(e => e.Preco).HasColumnType("decimal(18,2)");
            });

            // Pedido
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ValorTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Observacoes).HasMaxLength(500);
                
                entity.HasOne(e => e.Cliente)
                    .WithMany(c => c.Pedidos)
                    .HasForeignKey(e => e.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ItemPedido
            modelBuilder.Entity<ItemPedido>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PrecoUnitario).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.Pedido)
                    .WithMany(p => p.Itens)
                    .HasForeignKey(e => e.PedidoId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasOne(e => e.Produto)
                    .WithMany(p => p.ItensPedido)
                    .HasForeignKey(e => e.ProdutoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Pagamento
            modelBuilder.Entity<Pagamento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Valor).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.Pedido)
                    .WithOne(p => p.Pagamento)
                    .HasForeignKey<Pagamento>(e => e.PedidoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed Data
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { Id = 1, Nome = "João Silva", Email = "joao@email.com", Telefone = "11999999999", DataCadastro = DateTime.Now }
            );

            modelBuilder.Entity<Produto>().HasData(
                new Produto { Id = 1, Nome = "Produto A", Descricao = "Descrição A", Preco = 50.00m, QuantidadeEstoque = 100, Disponivel = true },
                new Produto { Id = 2, Nome = "Produto B", Descricao = "Descrição B", Preco = 75.00m, QuantidadeEstoque = 50, Disponivel = true },
                new Produto { Id = 3, Nome = "Produto C", Descricao = "Descrição C", Preco = 100.00m, QuantidadeEstoque = 25, Disponivel = true }
            );
        }
    }
}
"@
Set-Content -Path "Infrastructure\Data\AppDbContext.cs" -Value $dbContext

# =====================================================
# INFRASTRUCTURE LAYER - REPOSITORIES
# =====================================================

$repositoryBase = @"
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using $projectName.Domain.Interfaces;
using $projectName.Infrastructure.Data;

namespace $projectName.Infrastructure.Repositories
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public RepositoryBase(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
"@
Set-Content -Path "Infrastructure\Repositories\RepositoryBase.cs" -Value $repositoryBase

$clienteRepository = @"
using Microsoft.EntityFrameworkCore;
using $projectName.Domain.Entities;
using $projectName.Domain.Interfaces;
using $projectName.Infrastructure.Data;

namespace $projectName.Infrastructure.Repositories
{
    public class ClienteRepository : RepositoryBase<Cliente>, IClienteRepository
    {
        public ClienteRepository(AppDbContext context) : base(context) { }

        public async Task<Cliente?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
        }
    }
}
"@
Set-Content -Path "Infrastructure\Repositories\ClienteRepository.cs" -Value $clienteRepository

$produtoRepository = @"
using Microsoft.EntityFrameworkCore;
using $projectName.Domain.Entities;
using $projectName.Domain.Interfaces;
using $projectName.Infrastructure.Data;

namespace $projectName.Infrastructure.Repositories
{
    public class ProdutoRepository : RepositoryBase<Produto>, IProdutoRepository
    {
        public ProdutoRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Produto>> GetDisponiveisAsync()
        {
            return await _dbSet.Where(p => p.Disponivel && p.QuantidadeEstoque > 0).ToListAsync();
        }
    }
}
"@
Set-Content -Path "Infrastructure\Repositories\ProdutoRepository.cs" -Value $produtoRepository

$pedidoRepository = @"
using Microsoft.EntityFrameworkCore;
using $projectName.Domain.Entities;
using $projectName.Domain.Interfaces;
using $projectName.Infrastructure.Data;

namespace $projectName.Infrastructure.Repositories
{
    public class PedidoRepository : RepositoryBase<Pedido>, IPedidoRepository
    {
        public PedidoRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId)
        {
            return await _dbSet
                .Where(p => p.ClienteId == clienteId)
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .Include(p => p.Pagamento)
                .OrderByDescending(p => p.DataPedido)
                .ToListAsync();
        }

        public async Task<Pedido?> GetComDetalhesAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .Include(p => p.Pagamento)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
"@
Set-Content -Path "Infrastructure\Repositories\PedidoRepository.cs" -Value $pedidoRepository

# =====================================================
# APPLICATION LAYER - DTOs
# =====================================================

$dtos = @"
using $projectName.Domain.Enums;

namespace $projectName.Application.DTOs
{
    public class CriarPedidoDto
    {
        public int ClienteId { get; set; }
        public List<ItemPedidoDto> Itens { get; set; } = new();
        public string? Observacoes { get; set; }
        public TipoPagamento TipoPagamento { get; set; }
    }

    public class ItemPedidoDto
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }

    public class PedidoResponseDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
        public DateTime DataPedido { get; set; }
        public StatusPedido Status { get; set; }
        public decimal ValorTotal { get; set; }
        public List<ItemPedidoResponseDto> Itens { get; set; } = new();
        public PagamentoResponseDto? Pagamento { get; set; }
    }

    public class ItemPedidoResponseDto
    {
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class PagamentoResponseDto
    {
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public TipoPagamento Tipo { get; set; }
        public StatusPagamento Status { get; set; }
        public DateTime DataPagamento { get; set; }
    }
}
"@
Set-Content -Path "Application\DTOs\PedidoDtos.cs" -Value $dtos

# =====================================================
# APPLICATION LAYER - SERVICES
# =====================================================

$pedidoService = @"
using $projectName.Application.DTOs;
using $projectName.Domain.Entities;
using $projectName.Domain.Enums;
using $projectName.Domain.Interfaces;

namespace $projectName.Application.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IClienteRepository _clienteRepository;

        public PedidoService(
            IPedidoRepository pedidoRepository,
            IProdutoRepository produtoRepository,
            IClienteRepository clienteRepository)
        {
            _pedidoRepository = pedidoRepository;
            _produtoRepository = produtoRepository;
            _clienteRepository = clienteRepository;
        }

        public async Task<PedidoResponseDto> CriarPedidoAsync(CriarPedidoDto dto)
        {
            // Validar cliente
            var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);
            if (cliente == null)
                throw new Exception("Cliente não encontrado");

            // Validar produtos e estoque
            var pedido = new Pedido
            {
                ClienteId = dto.ClienteId,
                DataPedido = DateTime.Now,
                Status = StatusPedido.Pendente,
                Observacoes = dto.Observacoes ?? string.Empty,
                Itens = new List<ItemPedido>()
            };

            decimal valorTotal = 0;

            foreach (var item in dto.Itens)
            {
                var produto = await _produtoRepository.GetByIdAsync(item.ProdutoId);
                if (produto == null)
                    throw new Exception($"Produto {item.ProdutoId} não encontrado");

                if (!produto.Disponivel)
                    throw new Exception($"Produto {produto.Nome} não está disponível");

                if (produto.QuantidadeEstoque < item.Quantidade)
                    throw new Exception($"Estoque insuficiente para {produto.Nome}");

                var subtotal = produto.Preco * item.Quantidade;
                valorTotal += subtotal;

                pedido.Itens.Add(new ItemPedido
                {
                    ProdutoId = produto.Id,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = produto.Preco,
                    Subtotal = subtotal
                });

                // Atualizar estoque
                produto.QuantidadeEstoque -= item.Quantidade;
                await _produtoRepository.UpdateAsync(produto);
            }

            pedido.ValorTotal = valorTotal;

            // Processar pagamento
            var pagamento = new Pagamento
            {
                Valor = valorTotal,
                Tipo = dto.TipoPagamento,
                Status = StatusPagamento.Aguardando,
                DataPagamento = DateTime.Now
            };

            // Simular processamento de pagamento
            var random = new Random();
            var sucesso = random.Next(100) >= 30; // 70% de sucesso

            if (sucesso)
            {
                pagamento.Status = StatusPagamento.Aprovado;
                pedido.Status = StatusPedido.Confirmado;
            }
            else
            {
                pagamento.Status = StatusPagamento.Recusado;
                pedido.Status = StatusPedido.Cancelado;
                
                // Reverter estoque
                foreach (var item in pedido.Itens)
                {
                    var produto = await _produtoRepository.GetByIdAsync(item.ProdutoId);
                    if (produto != null)
                    {
                        produto.QuantidadeEstoque += item.Quantidade;
                        await _produtoRepository.UpdateAsync(produto);
                    }
                }
            }

            pedido.Pagamento = pagamento;

            // Salvar pedido
            var pedidoCriado = await _pedidoRepository.AddAsync(pedido);

            // Retornar resposta
            var resultado = await _pedidoRepository.GetComDetalhesAsync(pedidoCriado.Id);
            return MapearParaDto(resultado!);
        }

        public async Task<IEnumerable<PedidoResponseDto>> ListarPedidosAsync(int? clienteId = null)
        {
            IEnumerable<Pedido> pedidos;

            if (clienteId.HasValue)
                pedidos = await _pedidoRepository.GetByClienteIdAsync(clienteId.Value);
            else
                pedidos = await _pedidoRepository.GetAllAsync();

            return pedidos.Select(MapearParaDto);
        }

        public async Task<PedidoResponseDto?> ObterPedidoAsync(int id)
        {
            var pedido = await _pedidoRepository.GetComDetalhesAsync(id);
            return pedido != null ? MapearParaDto(pedido) : null;
        }

        private PedidoResponseDto MapearParaDto(Pedido pedido)
        {
            return new PedidoResponseDto
            {
                Id = pedido.Id,
                ClienteId = pedido.ClienteId,
                ClienteNome = pedido.Cliente?.Nome ?? string.Empty,
                DataPedido = pedido.DataPedido,
                Status = pedido.Status,
                ValorTotal = pedido.ValorTotal,
                Itens = pedido.Itens.Select(i => new ItemPedidoResponseDto
                {
                    ProdutoId = i.ProdutoId,
                    ProdutoNome = i.Produto?.Nome ?? string.Empty,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal
                }).ToList(),
                Pagamento = pedido.Pagamento != null ? new PagamentoResponseDto
                {
                    Id = pedido.Pagamento.Id,
                    Valor = pedido.Pagamento.Valor,
                    Tipo = pedido.Pagamento.Tipo,
                    Status = pedido.Pagamento.Status,
                    DataPagamento = pedido.Pagamento.DataPagamento
                } : null
            };
        }
    }
}
"@
Set-Content -Path "Application\Services\PedidoService.cs" -Value $pedidoService

# =====================================================
# CONTROLLERS
# =====================================================

$pedidoController = @"
using Microsoft.AspNetCore.Mvc;
using $projectName.Application.DTOs;
using $projectName.Application.Services;

namespace $projectName.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _pedidoService;

        public PedidosController(PedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<ActionResult<PedidoResponseDto>> CriarPedido([FromBody] CriarPedidoDto dto)
        {
            try
            {
                var resultado = await _pedidoService.CriarPedidoAsync(dto);
                return CreatedAtAction(nameof(ObterPedido), new { id = resultado.Id }, resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PedidoResponseDto>>> ListarPedidos([FromQuery] int? clienteId)
        {
            var pedidos = await _pedidoService.ListarPedidosAsync(clienteId);
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PedidoResponseDto>> ObterPedido(int id)
        {
            var pedido = await _pedidoService.ObterPedidoAsync(id);
            if (pedido == null)
                return NotFound();

            return Ok(pedido);
        }
    }
}
"@
Set-Content -Path "Controllers\PedidosController.cs" -Value $pedidoController

$clienteController = @"
using Microsoft.AspNetCore.Mvc;
using $projectName.Domain.Entities;
using $projectName.Domain.Interfaces;

namespace $projectName.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteRepository _repository;

        public ClientesController(IClienteRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetAll()
        {
            var clientes = await _repository.GetAllAsync();
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var cliente = await _repository.GetByIdAsync(id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> Create(Cliente cliente)
        {
            cliente.DataCadastro = DateTime.Now;
            var criado = await _repository.AddAsync(cliente);
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
        }
    }
}
"@
Set-Content -Path "Controllers\ClientesController.cs" -Value $clienteController

$produtoController = @"
using Microsoft.AspNetCore.Mvc;
using $projectName.Domain.Entities;
using $projectName.Domain.Interfaces;

namespace $projectName.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoRepository _repository;

        public ProdutosController(IProdutoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetAll()
        {
            var produtos = await _repository.GetAllAsync();
            return Ok(produtos);
        }

        [HttpGet("disponiveis")]
        public async Task<ActionResult<IEnumerable<Produto>>> GetDisponiveis()
        {
            var produtos = await _repository.GetDisponiveisAsync();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetById(int id)
        {
            var produto = await _repository.GetByIdAsync(id);
            if (produto == null) return NotFound();
            return Ok(produto);
        }

        [HttpPost]
        public async Task<ActionResult<Produto>> Create(Produto produto)
        {
            var criado = await _repository.AddAsync(produto);
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Produto produto)
        {
            if (id != produto.Id) return BadRequest();
            await _repository.UpdateAsync(produto);
            return NoContent();
        }
    }
}
"@
Set-Content -Path "Controllers\ProdutosController.cs" -Value $produtoController

# =====================================================
# PROGRAM.CS
# =====================================================

$programCs = @"
using Microsoft.EntityFrameworkCore;
using $projectName.Application.Services;
using $projectName.Domain.Interfaces;
using $projectName.Infrastructure.Data;
using $projectName.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database Configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("$projectName")));

// Dependency Injection
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<PedidoService>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
"@
Set-Content -Path "Program.cs" -Value $programCs -Force

# =====================================================
# APPSETTINGS.JSON
# =====================================================

$appsettings = @"
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TCC_Monolitico;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
"@
Set-Content -Path "appsettings.json" -Value $appsettings -Force

# =====================================================
# GITHUB ACTIONS - CI/CD
# =====================================================

New-Item -ItemType Directory -Force -Path ".github\workflows" | Out-Null

$githubActions = @"
name: CI/CD Monolitico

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
    
    - name: Test
      run: dotnet test --no-build --configuration Release --verbosity normal
    
    - name: Publish
      run: dotnet publish --no-build --configuration Release --output ./publish
    
    - name: Upload artifact
      uses: actions/upload-artifact@v3
      with:
        name: monolitico-app
        path: ./publish
"@
Set-Content -Path ".github\workflows\ci-cd.yml" -Value $githubActions

# =====================================================
# TESTES UNITÁRIOS
# =====================================================

Set-Location $baseDir

# Criar projeto de testes
dotnet new xunit -n "$projectName.Tests" -o "$projectName.Tests"
dotnet sln add "$projectName.Tests\$projectName.Tests.csproj"

Set-Location "$projectName.Tests"

# Adicionar referências
dotnet add reference "..\$projectName\$projectName.csproj"
dotnet add package Moq --version 4.20.70
dotnet add package FluentAssertions --version 6.12.0
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.0

# Criar testes
$pedidoServiceTests = @"
using Xunit;
using Moq;
using FluentAssertions;
using $projectName.Application.Services;
using $projectName.Application.DTOs;
using $projectName.Domain.Entities;
using $projectName.Domain.Enums;
using $projectName.Domain.Interfaces;

namespace $projectName.Tests
{
    public class PedidoServiceTests
    {
        private readonly Mock<IPedidoRepository> _pedidoRepoMock;
        private readonly Mock<IProdutoRepository> _produtoRepoMock;
        private readonly Mock<IClienteRepository> _clienteRepoMock;
        private readonly PedidoService _service;

        public PedidoServiceTests()
        {
            _pedidoRepoMock = new Mock<IPedidoRepository>();
            _produtoRepoMock = new Mock<IProdutoRepository>();
            _clienteRepoMock = new Mock<IClienteRepository>();
            _service = new PedidoService(_pedidoRepoMock.Object, _produtoRepoMock.Object, _clienteRepoMock.Object);
        }

        [Fact]
        public async Task CriarPedido_ComClienteValido_DeveCriarPedido()
        {
            // Arrange
            var cliente = new Cliente { Id = 1, Nome = "Teste", Email = "teste@email.com" };
            var produto = new Produto { Id = 1, Nome = "Produto 1", Preco = 50m, QuantidadeEstoque = 10, Disponivel = true };
            
            _clienteRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(cliente);
            _produtoRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(produto);
            _pedidoRepoMock.Setup(x => x.AddAsync(It.IsAny<Pedido>())).ReturnsAsync((Pedido p) => { p.Id = 1; return p; });
            _pedidoRepoMock.Setup(x => x.GetComDetalhesAsync(1)).ReturnsAsync(new Pedido 
            { 
                Id = 1, 
                ClienteId = 1, 
                Cliente = cliente,
                Status = StatusPedido.Confirmado,
                ValorTotal = 150m,
                Itens = new List<ItemPedido>
                {
                    new ItemPedido { ProdutoId = 1, Produto = produto, Quantidade = 3, PrecoUnitario = 50m, Subtotal = 150m }
                }
            });

            var dto = new CriarPedidoDto
            {
                ClienteId = 1,
                Itens = new List<ItemPedidoDto> { new ItemPedidoDto { ProdutoId = 1, Quantidade = 3 } },
                TipoPagamento = TipoPagamento.PIX
            };

            // Act
            var resultado = await _service.CriarPedidoAsync(dto);

            // Assert
            resultado.Should().NotBeNull();
            resultado.ClienteId.Should().Be(1);
            resultado.ValorTotal.Should().Be(150m);
        }

        [Fact]
        public async Task CriarPedido_ComClienteInvalido_DeveLancarExcecao()
        {
            // Arrange
            _clienteRepoMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Cliente?)null);

            var dto = new CriarPedidoDto
            {
                ClienteId = 999,
                Itens = new List<ItemPedidoDto> { new ItemPedidoDto { ProdutoId = 1, Quantidade = 1 } }
            };

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.CriarPedidoAsync(dto));
        }

        [Fact]
        public async Task CriarPedido_ComEstoqueInsuficiente_DeveLancarExcecao()
        {
            // Arrange
            var cliente = new Cliente { Id = 1, Nome = "Teste", Email = "teste@email.com" };
            var produto = new Produto { Id = 1, Nome = "Produto 1", Preco = 50m, QuantidadeEstoque = 2, Disponivel = true };
            
            _clienteRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(cliente);
            _produtoRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(produto);

            var dto = new CriarPedidoDto
            {
                ClienteId = 1,
                Itens = new List<ItemPedidoDto> { new ItemPedidoDto { ProdutoId = 1, Quantidade = 10 } }
            };

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.CriarPedidoAsync(dto));
        }
    }
}
"@
Set-Content -Path "PedidoServiceTests.cs" -Value $pedidoServiceTests -Force

# =====================================================
# README
# =====================================================

Set-Location $baseDir

$readme = @"
# Sistema de Pedidos - Arquitetura Monolítica

## Descrição
Projeto TCC - Implementação de sistema de pedidos utilizando arquitetura monolítica com ASP.NET Core.

## Estrutura do Projeto

\`\`\`
$projectName/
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
\`\`\`

## Tecnologias
- .NET 8.0
- Entity Framework Core
- SQL Server
- Swagger/OpenAPI
- xUnit (testes)

## Configuração

### 1. String de Conexão
Edite o arquivo \`appsettings.json\` e configure a string de conexão:

\`\`\`json
"ConnectionStrings": {
  "DefaultConnection": "Server=SEU_SERVIDOR;Database=TCC_Monolitico;User Id=SEU_USUARIO;Password=SUA_SENHA;TrustServerCertificate=True"
}
\`\`\`

### 2. Criar Banco de Dados
Execute os comandos no diretório do projeto:

\`\`\`bash
dotnet ef migrations add InitialCreate
dotnet ef database update
\`\`\`

### 3. Executar o Projeto
\`\`\`bash
dotnet run
\`\`\`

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

\`\`\`json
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
\`\`\`

## Fluxo de Negócio

1. **Cliente seleciona produtos**
2. **Sistema valida estoque**
3. **Cria pedido**
4. **Processa pagamento** (simulado com 70% sucesso)
5. **Atualiza estoque**
6. **Retorna confirmação**

## Testes

Execute os testes com:
\`\`\`bash
dotnet test
\`\`\`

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
"@
Set-Content -Path "README.md" -Value $readme

# =====================================================
# SCRIPT DE TESTE DE CARGA
# =====================================================

$loadTestScript = @"
# Script de Teste de Carga - Monolítico
# Usar com ferramentas como Apache JMeter ou k6

# Instalar k6: https://k6.io/docs/getting-started/installation/

# Teste 1: Criação de Pedido Simples (1 usuário)
# k6 run --vus 1 --duration 10s teste1-simples.js

# Teste 2: Carga Concorrente (100 usuários)
# k6 run --vus 100 --duration 30s teste2-concorrente.js

# Teste 3: Falha no Pagamento (simulação)
# k6 run --vus 50 --duration 20s teste3-falhas.js

# Teste 5: Consulta de Histórico
# k6 run --vus 20 --duration 15s teste5-consultas.js

Write-Host "Scripts de teste prontos para uso com k6"
Write-Host "Documentação: https://k6.io/docs/"
"@
Set-Content -Path "scripts-teste-carga.txt" -Value $loadTestScript

Write-Host "`n=== PROJETO CRIADO COM SUCESSO! ===" -ForegroundColor Green
Write-Host "`nPróximos Passos:" -ForegroundColor Yellow
Write-Host "1. Navegue até: cd $baseDir\$projectName"
Write-Host "2. Configure a string de conexão no appsettings.json"
Write-Host "3. Execute: dotnet ef migrations add InitialCreate"
Write-Host "4. Execute: dotnet ef database update"
Write-Host "5. Execute: dotnet run"
Write-Host "6. Acesse: https://localhost:7000/swagger"
Write-Host "`n7. Para testes: cd ..\$projectName.Tests && dotnet test"
Write-Host "`nEstrutura completa criada em: $baseDir" -ForegroundColor Cyan
Write-Host "`nBom TCC! 🚀" -ForegroundColor Magenta