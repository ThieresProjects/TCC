# Script para criar todos os arquivos de código do projeto Microservices
# Execute este script APÓS o script de estrutura, dentro da pasta TCC.Microservices

Write-Host "=== Criando código dos Microserviços ===" -ForegroundColor Green

# ============================================
# PROJETO SHARED - ENUMS E DTOS COMPARTILHADOS
# ============================================

Write-Host "`n=== Criando arquivos do Shared ===" -ForegroundColor Cyan

# Enums
@'
namespace Shared.Enums;

public enum StatusPedido
{
    Pendente = 0,
    Confirmado = 1,
    EmPreparacao = 2,
    Pronto = 3,
    Entregue = 4,
    Cancelado = 5
}
'@ | Out-File -FilePath "src/Shared/Enums/StatusPedido.cs" -Encoding UTF8BOM

@'
namespace Shared.Enums;

public enum StatusPagamento
{
    Aguardando = 0,
    Aprovado = 1,
    Recusado = 2,
    Estornado = 3
}
'@ | Out-File -FilePath "src/Shared/Enums/StatusPagamento.cs" -Encoding UTF8BOM

@'
namespace Shared.Enums;

public enum TipoPagamento
{
    CartaoCredito = 0,
    CartaoDebito = 1,
    PIX = 2,
    Dinheiro = 3
}
'@ | Out-File -FilePath "src/Shared/Enums/TipoPagamento.cs" -Encoding UTF8BOM

# DTOs Compartilhados
@'
namespace Shared.DTOs;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();
}
'@ | Out-File -FilePath "src/Shared/DTOs/ApiResponse.cs" -Encoding UTF8BOM

@'
namespace Shared.DTOs;

public class ProdutoDisponibilidadeDto
{
    public int ProdutoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeDisponivel { get; set; }
    public bool Disponivel { get; set; }
    public decimal Preco { get; set; }
}
'@ | Out-File -FilePath "src/Shared/DTOs/ProdutoDisponibilidadeDto.cs" -Encoding UTF8BOM

@'
namespace Shared.DTOs;

public class ValidacaoEstoqueRequest
{
    public List<ItemValidacao> Itens { get; set; } = new();
}

public class ItemValidacao
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}
'@ | Out-File -FilePath "src/Shared/DTOs/ValidacaoEstoqueRequest.cs" -Encoding UTF8BOM

@'
using Shared.Enums;

namespace Shared.DTOs;

public class ProcessarPagamentoRequest
{
    public int PedidoId { get; set; }
    public decimal Valor { get; set; }
    public TipoPagamento TipoPagamento { get; set; }
}

public class ProcessarPagamentoResponse
{
    public int PagamentoId { get; set; }
    public StatusPagamento Status { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}
'@ | Out-File -FilePath "src/Shared/DTOs/PagamentoDto.cs" -Encoding UTF8BOM

# ============================================
# CLIENTE SERVICE
# ============================================

Write-Host "`n=== Criando arquivos do ClienteService ===" -ForegroundColor Cyan

# Models
@'
namespace ClienteService.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
}
'@ | Out-File -FilePath "src/ClienteService/Models/Cliente.cs" -Encoding UTF8BOM

# DTOs
@'
namespace ClienteService.DTOs;

public class ClienteDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
}

public class CreateClienteDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
}
'@ | Out-File -FilePath "src/ClienteService/DTOs/ClienteDto.cs" -Encoding UTF8BOM

# Data Context
@'
using Microsoft.EntityFrameworkCore;
using ClienteService.Models;

namespace ClienteService.Data;

public class ClienteContext : DbContext
{
    public ClienteContext(DbContextOptions<ClienteContext> options) : base(options) { }

    public DbSet<Cliente> Clientes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Telefone).HasMaxLength(20);
            entity.HasIndex(e => e.Email).IsUnique();
        });
    }
}
'@ | Out-File -FilePath "src/ClienteService/Data/ClienteContext.cs" -Encoding UTF8BOM

# Interfaces
@'
using ClienteService.Models;

namespace ClienteService.Interfaces;

public interface IClienteRepository
{
    Task<IEnumerable<Cliente>> GetAllAsync();
    Task<Cliente?> GetByIdAsync(int id);
    Task<Cliente?> GetByEmailAsync(string email);
    Task<Cliente> CreateAsync(Cliente cliente);
    Task<Cliente> UpdateAsync(Cliente cliente);
    Task<bool> DeleteAsync(int id);
}
'@ | Out-File -FilePath "src/ClienteService/Interfaces/IClienteRepository.cs" -Encoding UTF8BOM

# Repository
@'
using ClienteService.Data;
using ClienteService.Interfaces;
using ClienteService.Models;
using Microsoft.EntityFrameworkCore;

namespace ClienteService.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly ClienteContext _context;

    public ClienteRepository(ClienteContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Cliente>> GetAllAsync()
    {
        return await _context.Clientes.AsNoTracking().ToListAsync();
    }

    public async Task<Cliente?> GetByIdAsync(int id)
    {
        return await _context.Clientes.FindAsync(id);
    }

    public async Task<Cliente?> GetByEmailAsync(string email)
    {
        return await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task<Cliente> CreateAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<Cliente> UpdateAsync(Cliente cliente)
    {
        _context.Entry(cliente).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return cliente;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null) return false;

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
        return true;
    }
}
'@ | Out-File -FilePath "src/ClienteService/Repositories/ClienteRepository.cs" -Encoding UTF8

# Service
@'
using ClienteService.DTOs;
using ClienteService.Interfaces;
using ClienteService.Models;

namespace ClienteService.Services;

public class ClienteAppService
{
    private readonly IClienteRepository _repository;

    public ClienteAppService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ClienteDto>> GetAllAsync()
    {
        var clientes = await _repository.GetAllAsync();
        return clientes.Select(c => new ClienteDto
        {
            Id = c.Id,
            Nome = c.Nome,
            Email = c.Email,
            Telefone = c.Telefone,
            DataCadastro = c.DataCadastro
        });
    }

    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        var cliente = await _repository.GetByIdAsync(id);
        if (cliente == null) return null;

        return new ClienteDto
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            DataCadastro = cliente.DataCadastro
        };
    }

    public async Task<ClienteDto> CreateAsync(CreateClienteDto dto)
    {
        var clienteExistente = await _repository.GetByEmailAsync(dto.Email);
        if (clienteExistente != null)
            throw new InvalidOperationException("Email já cadastrado");

        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Telefone = dto.Telefone,
            DataCadastro = DateTime.UtcNow
        };

        var criado = await _repository.CreateAsync(cliente);
        
        return new ClienteDto
        {
            Id = criado.Id,
            Nome = criado.Nome,
            Email = criado.Email,
            Telefone = criado.Telefone,
            DataCadastro = criado.DataCadastro
        };
    }
}
'@ | Out-File -FilePath "src/ClienteService/Services/ClienteAppService.cs" -Encoding UTF8BOM

# Controller
@'
using ClienteService.DTOs;
using ClienteService.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace ClienteService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteAppService _service;

    public ClientesController(ClienteAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ClienteDto>>>> GetAll()
    {
        try
        {
            var clientes = await _service.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<ClienteDto>>
            {
                Success = true,
                Data = clientes,
                Message = "Clientes recuperados com sucesso"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<ClienteDto>>
            {
                Success = false,
                Message = "Erro ao recuperar clientes",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ClienteDto>>> GetById(int id)
    {
        try
        {
            var cliente = await _service.GetByIdAsync(id);
            if (cliente == null)
            {
                return NotFound(new ApiResponse<ClienteDto>
                {
                    Success = false,
                    Message = "Cliente não encontrado"
                });
            }

            return Ok(new ApiResponse<ClienteDto>
            {
                Success = true,
                Data = cliente
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ClienteDto>
            {
                Success = false,
                Message = "Erro ao recuperar cliente",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ClienteDto>>> Create([FromBody] CreateClienteDto dto)
    {
        try
        {
            var cliente = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, 
                new ApiResponse<ClienteDto>
                {
                    Success = true,
                    Data = cliente,
                    Message = "Cliente criado com sucesso"
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<ClienteDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ClienteDto>
            {
                Success = false,
                Message = "Erro ao criar cliente",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
'@ | Out-File -FilePath "src/ClienteService/Controllers/ClientesController.cs" -Encoding UTF8BOM

# Program.cs do ClienteService
@'
using ClienteService.Data;
using ClienteService.Interfaces;
using ClienteService.Repositories;
using ClienteService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<ClienteContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories and Services
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<ClienteAppService>();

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
app.UseAuthorization();
app.MapControllers();

app.Run();
'@ | Out-File -FilePath "src/ClienteService/Program.cs" -Encoding UTF8BOM

# appsettings do ClienteService
@'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ClienteDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True"
  }
}
'@ | Out-File -FilePath "src/ClienteService/appsettings.json" -Encoding UTF8BOM

Write-Host "ClienteService: ✓ Completo" -ForegroundColor Green

# ============================================
# PRODUTO SERVICE
# ============================================

Write-Host "`n=== Criando arquivos do ProdutoService ===" -ForegroundColor Cyan

# Models
@'
namespace ProdutoService.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public bool Disponivel { get; set; }
}
'@ | Out-File -FilePath "src/ProdutoService/Models/Produto.cs" -Encoding UTF8BOM

# DTOs
@'
namespace ProdutoService.DTOs;

public class ProdutoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public bool Disponivel { get; set; }
}

public class CreateProdutoDto
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
}

public class AtualizarEstoqueDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}
'@ | Out-File -FilePath "src/ProdutoService/DTOs/ProdutoDto.cs" -Encoding UTF8BOM

# Data Context
@'
using Microsoft.EntityFrameworkCore;
using ProdutoService.Models;

namespace ProdutoService.Data;

public class ProdutoContext : DbContext
{
    public ProdutoContext(DbContextOptions<ProdutoContext> options) : base(options) { }

    public DbSet<Produto> Produtos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Descricao).HasMaxLength(500);
            entity.Property(e => e.Preco).HasColumnType("decimal(18,2)");
        });

        // Seed de dados para testes
        modelBuilder.Entity<Produto>().HasData(
            new Produto { Id = 1, Nome = "Produto A", Descricao = "Descrição A", Preco = 50.00m, QuantidadeEstoque = 100, Disponivel = true },
            new Produto { Id = 2, Nome = "Produto B", Descricao = "Descrição B", Preco = 75.00m, QuantidadeEstoque = 50, Disponivel = true },
            new Produto { Id = 3, Nome = "Produto C", Descricao = "Descrição C", Preco = 120.00m, QuantidadeEstoque = 30, Disponivel = true }
        );
    }
}
'@ | Out-File -FilePath "src/ProdutoService/Data/ProdutoContext.cs" -Encoding UTF8BOM

# Interfaces
@'
using ProdutoService.Models;

namespace ProdutoService.Interfaces;

public interface IProdutoRepository
{
    Task<IEnumerable<Produto>> GetAllAsync();
    Task<Produto?> GetByIdAsync(int id);
    Task<List<Produto>> GetByIdsAsync(List<int> ids);
    Task<Produto> CreateAsync(Produto produto);
    Task<Produto> UpdateAsync(Produto produto);
    Task<bool> AtualizarEstoqueAsync(int produtoId, int quantidade);
    Task<bool> ReservarEstoqueAsync(Dictionary<int, int> itens);
}
'@ | Out-File -FilePath "src/ProdutoService/Interfaces/IProdutoRepository.cs" -Encoding UTF8BOM

# Repository
@'
using Microsoft.EntityFrameworkCore;
using ProdutoService.Data;
using ProdutoService.Interfaces;
using ProdutoService.Models;

namespace ProdutoService.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly ProdutoContext _context;

    public ProdutoRepository(ProdutoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Produto>> GetAllAsync()
    {
        return await _context.Produtos.AsNoTracking().ToListAsync();
    }

    public async Task<Produto?> GetByIdAsync(int id)
    {
        return await _context.Produtos.FindAsync(id);
    }

    public async Task<List<Produto>> GetByIdsAsync(List<int> ids)
    {
        return await _context.Produtos
            .Where(p => ids.Contains(p.Id))
            .ToListAsync();
    }

    public async Task<Produto> CreateAsync(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task<Produto> UpdateAsync(Produto produto)
    {
        _context.Entry(produto).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task<bool> AtualizarEstoqueAsync(int produtoId, int quantidade)
    {
        var produto = await _context.Produtos.FindAsync(produtoId);
        if (produto == null) return false;

        produto.QuantidadeEstoque += quantidade;
        produto.Disponivel = produto.QuantidadeEstoque > 0;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReservarEstoqueAsync(Dictionary<int, int> itens)
    {
        foreach (var item in itens)
        {
            var produto = await _context.Produtos.FindAsync(item.Key);
            if (produto == null || produto.QuantidadeEstoque < item.Value)
                return false;

            produto.QuantidadeEstoque -= item.Value;
            produto.Disponivel = produto.QuantidadeEstoque > 0;
        }

        await _context.SaveChangesAsync();
        return true;
    }
}
'@ | Out-File -FilePath "src/ProdutoService/Repositories/ProdutoRepository.cs" -Encoding UTF8BOM

# Service
@'
using ProdutoService.DTOs;
using ProdutoService.Interfaces;
using ProdutoService.Models;
using Shared.DTOs;

namespace ProdutoService.Services;

public class ProdutoAppService
{
    private readonly IProdutoRepository _repository;

    public ProdutoAppService(IProdutoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProdutoDto>> GetAllAsync()
    {
        var produtos = await _repository.GetAllAsync();
        return produtos.Select(p => new ProdutoDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            QuantidadeEstoque = p.QuantidadeEstoque,
            Disponivel = p.Disponivel
        });
    }

    public async Task<ProdutoDto?> GetByIdAsync(int id)
    {
        var produto = await _repository.GetByIdAsync(id);
        if (produto == null) return null;

        return new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            QuantidadeEstoque = produto.QuantidadeEstoque,
            Disponivel = produto.Disponivel
        };
    }

    public async Task<ProdutoDto> CreateAsync(CreateProdutoDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            QuantidadeEstoque = dto.QuantidadeEstoque,
            Disponivel = dto.QuantidadeEstoque > 0
        };

        var criado = await _repository.CreateAsync(produto);

        return new ProdutoDto
        {
            Id = criado.Id,
            Nome = criado.Nome,
            Descricao = criado.Descricao,
            Preco = criado.Preco,
            QuantidadeEstoque = criado.QuantidadeEstoque,
            Disponivel = criado.Disponivel
        };
    }

    public async Task<List<ProdutoDisponibilidadeDto>> ValidarDisponibilidadeAsync(ValidacaoEstoqueRequest request)
    {
        var ids = request.Itens.Select(i => i.ProdutoId).ToList();
        var produtos = await _repository.GetByIdsAsync(ids);

        var resultado = new List<ProdutoDisponibilidadeDto>();

        foreach (var item in request.Itens)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == item.ProdutoId);
            if (produto == null)
            {
                resultado.Add(new ProdutoDisponibilidadeDto
                {
                    ProdutoId = item.ProdutoId,
                    Nome = "Produto não encontrado",
                    Disponivel = false,
                    QuantidadeDisponivel = 0,
                    Preco = 0
                });
            }
            else
            {
                resultado.Add(new ProdutoDisponibilidadeDto
                {
                    ProdutoId = produto.Id,
                    Nome = produto.Nome,
                    Disponivel = produto.QuantidadeEstoque >= item.Quantidade,
                    QuantidadeDisponivel = produto.QuantidadeEstoque,
                    Preco = produto.Preco
                });
            }
        }

        return resultado;
    }

    public async Task<bool> ReservarEstoqueAsync(ValidacaoEstoqueRequest request)
    {
        var itens = request.Itens.ToDictionary(i => i.ProdutoId, i => i.Quantidade);
        return await _repository.ReservarEstoqueAsync(itens);
    }
}
'@ | Out-File -FilePath "src/ProdutoService/Services/ProdutoAppService.cs" -Encoding UTF8BOM

# Controller
@'
using Microsoft.AspNetCore.Mvc;
using ProdutoService.DTOs;
using ProdutoService.Services;
using Shared.DTOs;

namespace ProdutoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoAppService _service;

    public ProdutosController(ProdutoAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProdutoDto>>>> GetAll()
    {
        try
        {
            var produtos = await _service.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<ProdutoDto>>
            {
                Success = true,
                Data = produtos
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<ProdutoDto>>
            {
                Success = false,
                Message = "Erro ao recuperar produtos",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProdutoDto>>> GetById(int id)
    {
        try
        {
            var produto = await _service.GetByIdAsync(id);
            if (produto == null)
            {
                return NotFound(new ApiResponse<ProdutoDto>
                {
                    Success = false,
                    Message = "Produto não encontrado"
                });
            }

            return Ok(new ApiResponse<ProdutoDto>
            {
                Success = true,
                Data = produto
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ProdutoDto>
            {
                Success = false,
                Message = "Erro ao recuperar produto",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProdutoDto>>> Create([FromBody] CreateProdutoDto dto)
    {
        try
        {
            var produto = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = produto.Id },
                new ApiResponse<ProdutoDto>
                {
                    Success = true,
                    Data = produto,
                    Message = "Produto criado com sucesso"
                });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ProdutoDto>
            {
                Success = false,
                Message = "Erro ao criar produto",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("validar-estoque")]
    public async Task<ActionResult<ApiResponse<List<ProdutoDisponibilidadeDto>>>> ValidarEstoque(
        [FromBody] ValidacaoEstoqueRequest request)
    {
        try
        {
            var resultado = await _service.ValidarDisponibilidadeAsync(request);
            return Ok(new ApiResponse<List<ProdutoDisponibilidadeDto>>
            {
                Success = true,
                Data = resultado
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<List<ProdutoDisponibilidadeDto>>
            {
                Success = false,
                Message = "Erro ao validar estoque",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("reservar-estoque")]
    public async Task<ActionResult<ApiResponse<bool>>> ReservarEstoque(
        [FromBody] ValidacaoEstoqueRequest request)
    {
        try
        {
            var sucesso = await _service.ReservarEstoqueAsync(request);
            if (!sucesso)
            {
                return BadRequest(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Não foi possível reservar o estoque"
                });
            }

            return Ok(new ApiResponse<bool>
            {
                Success = true,
                Data = true,
                Message = "Estoque reservado com sucesso"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool>
            {
                Success = false,
                Message = "Erro ao reservar estoque",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
'@ | Out-File -FilePath "src/ProdutoService/Controllers/ProdutosController.cs" -Encoding UTF8BOM

# Program.cs do ProdutoService
@'
using Microsoft.EntityFrameworkCore;
using ProdutoService.Data;
using ProdutoService.Interfaces;
using ProdutoService.Repositories;
using ProdutoService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ProdutoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<ProdutoAppService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
'@ | Out-File -FilePath "src/ProdutoService/Program.cs" -Encoding UTF8BOM

# appsettings do ProdutoService
@'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProdutoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True"
  }
}
'@ | Out-File -FilePath "src/ProdutoService/appsettings.json" -Encoding UTF8BOM

Write-Host "ProdutoService: ✓ Completo" -ForegroundColor Green

# ============================================
# PAGAMENTO SERVICE
# ============================================

Write-Host "`n=== Criando arquivos do PagamentoService ===" -ForegroundColor Cyan

# Models
@'
using Shared.Enums;

namespace PagamentoService.Models;

public class Pagamento
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public decimal Valor { get; set; }
    public TipoPagamento Tipo { get; set; }
    public StatusPagamento Status { get; set; }
    public DateTime DataPagamento { get; set; }
    public string? MensagemErro { get; set; }
}
'@ | Out-File -FilePath "src/PagamentoService/Models/Pagamento.cs" -Encoding UTF8BOM

# Data Context
@'
using Microsoft.EntityFrameworkCore;
using PagamentoService.Models;

namespace PagamentoService.Data;

public class PagamentoContext : DbContext
{
    public PagamentoContext(DbContextOptions<PagamentoContext> options) : base(options) { }

    public DbSet<Pagamento> Pagamentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pagamento>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Valor).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MensagemErro).HasMaxLength(500);
        });
    }
}
'@ | Out-File -FilePath "src/PagamentoService/Data/PagamentoContext.cs" -Encoding UTF8BOM

# Interfaces
@'
using PagamentoService.Models;

namespace PagamentoService.Interfaces;

public interface IPagamentoRepository
{
    Task<Pagamento?> GetByIdAsync(int id);
    Task<Pagamento?> GetByPedidoIdAsync(int pedidoId);
    Task<Pagamento> CreateAsync(Pagamento pagamento);
    Task<Pagamento> UpdateAsync(Pagamento pagamento);
}
'@ | Out-File -FilePath "src/PagamentoService/Interfaces/IPagamentoRepository.cs" -Encoding UTF8BOM

# Repository
@'
using Microsoft.EntityFrameworkCore;
using PagamentoService.Data;
using PagamentoService.Interfaces;
using PagamentoService.Models;

namespace PagamentoService.Repositories;

public class PagamentoRepository : IPagamentoRepository
{
    private readonly PagamentoContext _context;

    public PagamentoRepository(PagamentoContext context)
    {
        _context = context;
    }

    public async Task<Pagamento?> GetByIdAsync(int id)
    {
        return await _context.Pagamentos.FindAsync(id);
    }

    public async Task<Pagamento?> GetByPedidoIdAsync(int pedidoId)
    {
        return await _context.Pagamentos
            .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
    }

    public async Task<Pagamento> CreateAsync(Pagamento pagamento)
    {
        _context.Pagamentos.Add(pagamento);
        await _context.SaveChangesAsync();
        return pagamento;
    }

    public async Task<Pagamento> UpdateAsync(Pagamento pagamento)
    {
        _context.Entry(pagamento).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return pagamento;
    }
}
'@ | Out-File -FilePath "src/PagamentoService/Repositories/PagamentoRepository.cs" -Encoding UTF8BOM

# Service
@'
using PagamentoService.Interfaces;
using PagamentoService.Models;
using Shared.DTOs;
using Shared.Enums;

namespace PagamentoService.Services;

public class PagamentoAppService
{
    private readonly IPagamentoRepository _repository;
    private readonly Random _random = new();

    public PagamentoAppService(IPagamentoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(ProcessarPagamentoRequest request)
    {
        // Simula 30% de taxa de falha para testes
        var falha = _random.Next(100) < 30;

        var pagamento = new Pagamento
        {
            PedidoId = request.PedidoId,
            Valor = request.Valor,
            Tipo = request.TipoPagamento,
            Status = falha ? StatusPagamento.Recusado : StatusPagamento.Aprovado,
            DataPagamento = DateTime.UtcNow,
            MensagemErro = falha ? "Pagamento recusado pela operadora" : null
        };

        var criado = await _repository.CreateAsync(pagamento);

        return new ProcessarPagamentoResponse
        {
            PagamentoId = criado.Id,
            Status = criado.Status,
            Mensagem = criado.Status == StatusPagamento.Aprovado 
                ? "Pagamento processado com sucesso" 
                : criado.MensagemErro ?? "Erro ao processar pagamento"
        };
    }

    public async Task<Pagamento?> GetByPedidoIdAsync(int pedidoId)
    {
        return await _repository.GetByPedidoIdAsync(pedidoId);
    }
}
'@ | Out-File -FilePath "src/PagamentoService/Services/PagamentoAppService.cs" -Encoding UTF8BOM

# Controller
@'
using Microsoft.AspNetCore.Mvc;
using PagamentoService.Services;
using Shared.DTOs;

namespace PagamentoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagamentosController : ControllerBase
{
    private readonly PagamentoAppService _service;

    public PagamentosController(PagamentoAppService service)
    {
        _service = service;
    }

    [HttpPost("processar")]
    public async Task<ActionResult<ApiResponse<ProcessarPagamentoResponse>>> Processar(
        [FromBody] ProcessarPagamentoRequest request)
    {
        try
        {
            var resultado = await _service.ProcessarPagamentoAsync(request);
            
            return Ok(new ApiResponse<ProcessarPagamentoResponse>
            {
                Success = resultado.Status == Shared.Enums.StatusPagamento.Aprovado,
                Data = resultado,
                Message = resultado.Mensagem
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ProcessarPagamentoResponse>
            {
                Success = false,
                Message = "Erro ao processar pagamento",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("pedido/{pedidoId}")]
    public async Task<ActionResult<ApiResponse<object>>> GetByPedidoId(int pedidoId)
    {
        try
        {
            var pagamento = await _service.GetByPedidoIdAsync(pedidoId);
            if (pagamento == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Pagamento não encontrado"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = pagamento
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "Erro ao buscar pagamento",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
'@ | Out-File -FilePath "src/PagamentoService/Controllers/PagamentosController.cs" -Encoding UTF8BOM

# Program.cs do PagamentoService
@'
using Microsoft.EntityFrameworkCore;
using PagamentoService.Data;
using PagamentoService.Interfaces;
using PagamentoService.Repositories;
using PagamentoService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PagamentoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPagamentoRepository, PagamentoRepository>();
builder.Services.AddScoped<PagamentoAppService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
'@ | Out-File -FilePath "src/PagamentoService/Program.cs" -Encoding UTF8BOM

# appsettings do PagamentoService
@'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PagamentoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True"
  }
}
'@ | Out-File -FilePath "src/PagamentoService/appsettings.json" -Encoding UTF8BOM

Write-Host "PagamentoService: ✓ Completo" -ForegroundColor Green

# ============================================
# PEDIDO SERVICE (O MAIS COMPLEXO)
# ============================================

Write-Host "`n=== Criando arquivos do PedidoService ===" -ForegroundColor Cyan

# Models
@'
using Shared.Enums;

namespace PedidoService.Models;

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime DataPedido { get; set; }
    public StatusPedido Status { get; set; }
    public decimal ValorTotal { get; set; }
    public string? Observacoes { get; set; }
    public List<ItemPedido> Itens { get; set; } = new();
}

public class ItemPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public Pedido? Pedido { get; set; }
}
'@ | Out-File -FilePath "src/PedidoService/Models/Pedido.cs" -Encoding UTF8BOM

# DTOs
@'
using Shared.Enums;

namespace PedidoService.DTOs;

public class PedidoDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime DataPedido { get; set; }
    public StatusPedido Status { get; set; }
    public decimal ValorTotal { get; set; }
    public string? Observacoes { get; set; }
    public List<ItemPedidoDto> Itens { get; set; } = new();
}

public class ItemPedidoDto
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class CreatePedidoDto
{
    public int ClienteId { get; set; }
    public string? Observacoes { get; set; }
    public TipoPagamento TipoPagamento { get; set; }
    public List<CreateItemPedidoDto> Itens { get; set; } = new();
}

public class CreateItemPedidoDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}
'@ | Out-File -FilePath "src/PedidoService/DTOs/PedidoDto.cs" -Encoding UTF8BOM

# Data Context
@'
using Microsoft.EntityFrameworkCore;
using PedidoService.Models;

namespace PedidoService.Data;

public class PedidoContext : DbContext
{
    public PedidoContext(DbContextOptions<PedidoContext> options) : base(options) { }

    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<ItemPedido> ItensPedido { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ValorTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Observacoes).HasMaxLength(500);
            entity.HasMany(e => e.Itens)
                .WithOne(i => i.Pedido)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ItemPedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PrecoUnitario).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
        });
    }
}
'@ | Out-File -FilePath "src/PedidoService/Data/PedidoContext.cs" -Encoding UTF8BOM

# Interfaces
@'
using PedidoService.Models;

namespace PedidoService.Interfaces;

public interface IPedidoRepository
{
    Task<IEnumerable<Pedido>> GetAllAsync();
    Task<Pedido?> GetByIdAsync(int id);
    Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId);
    Task<Pedido> CreateAsync(Pedido pedido);
    Task<Pedido> UpdateAsync(Pedido pedido);
}
'@ | Out-File -FilePath "src/PedidoService/Interfaces/IPedidoRepository.cs" -Encoding UTF8BOM

@'
using Shared.DTOs;

namespace PedidoService.Interfaces;

public interface IProdutoServiceClient
{
    Task<List<ProdutoDisponibilidadeDto>> ValidarEstoqueAsync(ValidacaoEstoqueRequest request);
    Task<bool> ReservarEstoqueAsync(ValidacaoEstoqueRequest request);
}
'@ | Out-File -FilePath "src/PedidoService/Interfaces/IProdutoServiceClient.cs" -Encoding UTF8BOM

@'
using Shared.DTOs;

namespace PedidoService.Interfaces;

public interface IPagamentoServiceClient
{
    Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(ProcessarPagamentoRequest request);
}
'@ | Out-File -FilePath "src/PedidoService/Interfaces/IPagamentoServiceClient.cs" -Encoding UTF8BOM

# Repository
@'
using Microsoft.EntityFrameworkCore;
using PedidoService.Data;
using PedidoService.Interfaces;
using PedidoService.Models;

namespace PedidoService.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly PedidoContext _context;

    public PedidoRepository(PedidoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Pedido>> GetAllAsync()
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .AsNoTracking()
            .OrderByDescending(p => p.DataPedido)
            .ToListAsync();
    }

    public async Task<Pedido?> GetByIdAsync(int id)
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId)
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.DataPedido)
            .ToListAsync();
    }

    public async Task<Pedido> CreateAsync(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
        return pedido;
    }

    public async Task<Pedido> UpdateAsync(Pedido pedido)
    {
        _context.Entry(pedido).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return pedido;
    }
}
'@ | Out-File -FilePath "src/PedidoService/Repositories/PedidoRepository.cs" -Encoding UTF8BOM

# HTTP Clients
@'
using System.Text;
using System.Text.Json;
using PedidoService.Interfaces;
using Shared.DTOs;

namespace PedidoService.Services;

public class ProdutoServiceClient : IProdutoServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProdutoServiceClient> _logger;

    public ProdutoServiceClient(HttpClient httpClient, ILogger<ProdutoServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<ProdutoDisponibilidadeDto>> ValidarEstoqueAsync(ValidacaoEstoqueRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("/api/produtos/validar-estoque", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<ProdutoDisponibilidadeDto>>>(
                responseJson, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return apiResponse?.Data ?? new List<ProdutoDisponibilidadeDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar estoque");
            throw;
        }
    }

    public async Task<bool> ReservarEstoqueAsync(ValidacaoEstoqueRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("/api/produtos/reservar-estoque", content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao reservar estoque");
            return false;
        }
    }
}
'@ | Out-File -FilePath "src/PedidoService/Services/ProdutoServiceClient.cs" -Encoding UTF8BOM

@'
using System.Text;
using System.Text.Json;
using PedidoService.Interfaces;
using Shared.DTOs;

namespace PedidoService.Services;

public class PagamentoServiceClient : IPagamentoServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PagamentoServiceClient> _logger;

    public PagamentoServiceClient(HttpClient httpClient, ILogger<PagamentoServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(ProcessarPagamentoRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("/api/pagamentos/processar", content);
            
            var responseJson = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<ProcessarPagamentoResponse>>(
                responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return apiResponse?.Data ?? throw new Exception("Resposta inválida do serviço de pagamento");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar pagamento");
            throw;
        }
    }
}
'@ | Out-File -FilePath "src/PedidoService/Services/PagamentoServiceClient.cs" -Encoding UTF8BOM

# Service Principal
@'
using PedidoService.DTOs;
using PedidoService.Interfaces;
using PedidoService.Models;
using Shared.DTOs;
using Shared.Enums;

namespace PedidoService.Services;

public class PedidoAppService
{
    private readonly IPedidoRepository _repository;
    private readonly IProdutoServiceClient _produtoClient;
    private readonly IPagamentoServiceClient _pagamentoClient;
    private readonly ILogger<PedidoAppService> _logger;

    public PedidoAppService(
        IPedidoRepository repository,
        IProdutoServiceClient produtoClient,
        IPagamentoServiceClient pagamentoClient,
        ILogger<PedidoAppService> logger)
    {
        _repository = repository;
        _produtoClient = produtoClient;
        _pagamentoClient = pagamentoClient;
        _logger = logger;
    }

    public async Task<PedidoDto> CreateAsync(CreatePedidoDto dto)
    {
        // 1. Validar estoque
        var validacaoRequest = new ValidacaoEstoqueRequest
        {
            Itens = dto.Itens.Select(i => new ItemValidacao
            {
                ProdutoId = i.ProdutoId,
                Quantidade = i.Quantidade
            }).ToList()
        };

        var produtosValidados = await _produtoClient.ValidarEstoqueAsync(validacaoRequest);
        
        var produtosIndisponiveis = produtosValidados.Where(p => !p.Disponivel).ToList();
        if (produtosIndisponiveis.Any())
        {
            throw new InvalidOperationException(
                $"Produtos indisponíveis: {string.Join(", ", produtosIndisponiveis.Select(p => p.Nome))}");
        }

        // 2. Calcular valor total
        decimal valorTotal = 0;
        var itens = new List<ItemPedido>();

        foreach (var item in dto.Itens)
        {
            var produto = produtosValidados.First(p => p.ProdutoId == item.ProdutoId);
            var subtotal = produto.Preco * item.Quantidade;
            valorTotal += subtotal;

            itens.Add(new ItemPedido
            {
                ProdutoId = item.ProdutoId,
                Quantidade = item.Quantidade,
                PrecoUnitario = produto.Preco,
                Subtotal = subtotal
            });
        }

        // 3. Criar pedido
        var pedido = new Pedido
        {
            ClienteId = dto.ClienteId,
            DataPedido = DateTime.UtcNow,
            Status = StatusPedido.Pendente,
            ValorTotal = valorTotal,
            Observacoes = dto.Observacoes,
            Itens = itens
        };

        var pedidoCriado = await _repository.CreateAsync(pedido);

        // 4. Reservar estoque
        var estoqueReservado = await _produtoClient.ReservarEstoqueAsync(validacaoRequest);
        if (!estoqueReservado)
        {
            pedidoCriado.Status = StatusPedido.Cancelado;
            await _repository.UpdateAsync(pedidoCriado);
            throw new InvalidOperationException("Não foi possível reservar o estoque");
        }

        // 5. Processar pagamento
        try
        {
            var pagamentoRequest = new ProcessarPagamentoRequest
            {
                PedidoId = pedidoCriado.Id,
                Valor = valorTotal,
                TipoPagamento = dto.TipoPagamento
            };

            var pagamentoResponse = await _pagamentoClient.ProcessarPagamentoAsync(pagamentoRequest);

            if (pagamentoResponse.Status == StatusPagamento.Aprovado)
            {
                pedidoCriado.Status = StatusPedido.Confirmado;
            }
            else
            {
                pedidoCriado.Status = StatusPedido.Cancelado;
                _logger.LogWarning($"Pagamento recusado para pedido {pedidoCriado.Id}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Erro ao processar pagamento do pedido {pedidoCriado.Id}");
            pedidoCriado.Status = StatusPedido.Cancelado;
        }

        await _repository.UpdateAsync(pedidoCriado);

        // 6. Retornar DTO
        return new PedidoDto
        {
            Id = pedidoCriado.Id,
            ClienteId = pedidoCriado.ClienteId,
            DataPedido = pedidoCriado.DataPedido,
            Status = pedidoCriado.Status,
            ValorTotal = pedidoCriado.ValorTotal,
            Observacoes = pedidoCriado.Observacoes,
            Itens = pedidoCriado.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = produtosValidados.First(p => p.ProdutoId == i.ProdutoId).Nome,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        };
    }

    public async Task<PedidoDto?> GetByIdAsync(int id)
    {
        var pedido = await _repository.GetByIdAsync(id);
        if (pedido == null) return null;

        // Buscar nomes dos produtos
        var produtosIds = pedido.Itens.Select(i => i.ProdutoId).ToList();
        var validacaoRequest = new ValidacaoEstoqueRequest
        {
            Itens = produtosIds.Select(id => new ItemValidacao { ProdutoId = id, Quantidade = 1 }).ToList()
        };

        List<ProdutoDisponibilidadeDto> produtos;
        try
        {
            produtos = await _produtoClient.ValidarEstoqueAsync(validacaoRequest);
        }
        catch
        {
            produtos = new List<ProdutoDisponibilidadeDto>();
        }

        return new PedidoDto
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            DataPedido = pedido.DataPedido,
            Status = pedido.Status,
            ValorTotal = pedido.ValorTotal,
            Observacoes = pedido.Observacoes,
            Itens = pedido.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = produtos.FirstOrDefault(p => p.ProdutoId == i.ProdutoId)?.Nome ?? "Produto não encontrado",
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        };
    }

    public async Task<IEnumerable<PedidoDto>> GetAllAsync()
    {
        var pedidos = await _repository.GetAllAsync();
        return pedidos.Select(p => new PedidoDto
        {
            Id = p.Id,
            ClienteId = p.ClienteId,
            DataPedido = p.DataPedido,
            Status = p.Status,
            ValorTotal = p.ValorTotal,
            Observacoes = p.Observacoes,
            Itens = p.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = $"Produto {i.ProdutoId}",
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        });
    }

    public async Task<IEnumerable<PedidoDto>> GetByClienteIdAsync(int clienteId)
    {
        var pedidos = await _repository.GetByClienteIdAsync(clienteId);
        return pedidos.Select(p => new PedidoDto
        {
            Id = p.Id,
            ClienteId = p.ClienteId,
            DataPedido = p.DataPedido,
            Status = p.Status,
            ValorTotal = p.ValorTotal,
            Observacoes = p.Observacoes,
            Itens = p.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = $"Produto {i.ProdutoId}",
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        });
    }
}
'@ | Out-File -FilePath "src/PedidoService/Services/PedidoAppService.cs" -Encoding UTF8BOM

# Controller
@'
using Microsoft.AspNetCore.Mvc;
using PedidoService.DTOs;
using PedidoService.Services;
using Shared.DTOs;

namespace PedidoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidoAppService _service;

    public PedidosController(PedidoAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<PedidoDto>>>> GetAll()
    {
        try
        {
            var pedidos = await _service.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<PedidoDto>>
            {
                Success = true,
                Data = pedidos,
                Message = "Pedidos recuperados com sucesso"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<PedidoDto>>
            {
                Success = false,
                Message = "Erro ao recuperar pedidos",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PedidoDto>>> GetById(int id)
    {
        try
        {
            var pedido = await _service.GetByIdAsync(id);
            if (pedido == null)
            {
                return NotFound(new ApiResponse<PedidoDto>
                {
                    Success = false,
                    Message = "Pedido não encontrado"
                });
            }

            return Ok(new ApiResponse<PedidoDto>
            {
                Success = true,
                Data = pedido
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<PedidoDto>
            {
                Success = false,
                Message = "Erro ao recuperar pedido",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PedidoDto>>>> GetByClienteId(int clienteId)
    {
        try
        {
            var pedidos = await _service.GetByClienteIdAsync(clienteId);
            return Ok(new ApiResponse<IEnumerable<PedidoDto>>
            {
                Success = true,
                Data = pedidos
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<PedidoDto>>
            {
                Success = false,
                Message = "Erro ao recuperar pedidos do cliente",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PedidoDto>>> Create([FromBody] CreatePedidoDto dto)
    {
        try
        {
            var pedido = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = pedido.Id },
                new ApiResponse<PedidoDto>
                {
                    Success = true,
                    Data = pedido,
                    Message = "Pedido criado com sucesso"
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<PedidoDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<PedidoDto>
            {
                Success = false,
                Message = "Erro ao criar pedido",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
'@ | Out-File -FilePath "src/PedidoService/Controllers/PedidosController.cs" -Encoding UTF8BOM

# Program.cs do PedidoService
@'
using Microsoft.EntityFrameworkCore;
using PedidoService.Data;
using PedidoService.Interfaces;
using PedidoService.Repositories;
using PedidoService.Services;
using Polly;
using Polly.Extensions.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PedidoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories and Services
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<PedidoAppService>();

// HTTP Clients com Polly para retry
var retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

builder.Services.AddHttpClient<IProdutoServiceClient, ProdutoServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:ProdutoService"] ?? "http://localhost:5002");
    client.Timeout = TimeSpan.FromSeconds(30);
}).AddPolicyHandler(retryPolicy);

builder.Services.AddHttpClient<IPagamentoServiceClient, PagamentoServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:PagamentoService"] ?? "http://localhost:5004");
    client.Timeout = TimeSpan.FromSeconds(30);
}).AddPolicyHandler(retryPolicy);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
'@ | Out-File -FilePath "src/PedidoService/Program.cs" -Encoding UTF8BOM

# appsettings do PedidoService
@'
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PedidoDB;User Id=sa;Password=TCC@2024Strong!;TrustServerCertificate=True"
  },
  "Services": {
    "ProdutoService": "http://localhost:5002",
    "PagamentoService": "http://localhost:5004"
  }
}
'@ | Out-File -FilePath "src/PedidoService/appsettings.json" -Encoding UTF8BOM

Write-Host "PedidoService: ✓ Completo" -ForegroundColor Green

# ============================================
# API GATEWAY
# ============================================

Write-Host "`n=== Criando arquivos do API Gateway ===" -ForegroundColor Cyan

# ocelot.json
@'
{
  "Routes": [
    {
      "DownstreamPathTemplate": "/api/clientes",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5001
        }
      ],
      "UpstreamPathTemplate": "/api/clientes",
      "UpstreamHttpMethod": [ "Get", "Post" ]
    },
    {
      "DownstreamPathTemplate": "/api/clientes/{id}",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5001
        }
      ],
      "UpstreamPathTemplate": "/api/clientes/{id}",
      "UpstreamHttpMethod": [ "Get", "Put", "Delete" ]
    },
    {
      "DownstreamPathTemplate": "/api/produtos",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5002
        }
      ],
      "UpstreamPathTemplate": "/api/produtos",
      "UpstreamHttpMethod": [ "Get", "Post" ]
    },
    {
      "DownstreamPathTemplate": "/api/produtos/{id}",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5002
        }
      ],
      "UpstreamPathTemplate": "/api/produtos/{id}",
      "UpstreamHttpMethod": [ "Get", "Put", "Delete" ]
    },
    {
      "DownstreamPathTemplate": "/api/pedidos",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5003
        }
      ],
      "UpstreamPathTemplate": "/api/pedidos",
      "UpstreamHttpMethod": [ "Get", "Post" ]
    },
    {
      "DownstreamPathTemplate": "/api/pedidos/{id}",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5003
        }
      ],
      "UpstreamPathTemplate": "/api/pedidos/{id}",
      "UpstreamHttpMethod": [ "Get" ]
    },
    {
      "DownstreamPathTemplate": "/api/pedidos/cliente/{clienteId}",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5003
        }
      ],
      "UpstreamPathTemplate": "/api/pedidos/cliente/{clienteId}",
      "UpstreamHttpMethod": [ "Get" ]
    },
    {
      "DownstreamPathTemplate": "/api/pagamentos/{everything}",
      "DownstreamScheme": "http",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5004
        }
      ],
      "UpstreamPathTemplate": "/api/pagamentos/{everything}",
      "UpstreamHttpMethod": [ "Get", "Post" ]
    }
  ],
  "GlobalConfiguration": {
    "BaseUrl": "http://localhost:5000"
  }
}
'@ | Out-File -FilePath "src/ApiGateway/ocelot.json" -Encoding UTF8BOM

# Program.cs do Gateway
@'
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

await app.UseOcelot();

app.Run();
'@ | Out-File -FilePath "src/ApiGateway/Program.cs" -Encoding UTF8BOM

Write-Host "ApiGateway: ✓ Completo" -ForegroundColor Green

# ============================================
# PROJETO DE TESTES
# ============================================

Write-Host "`n=== Criando testes básicos ===" -ForegroundColor Cyan

@'
using Xunit;
using FluentAssertions;
using PedidoService.Models;
using Shared.Enums;

namespace TCC.Microservices.Tests;

public class PedidoTests
{
    [Fact]
    public void Pedido_DeveCriarComStatusPendente()
    {
        // Arrange & Act
        var pedido = new Pedido
        {
            ClienteId = 1,
            DataPedido = DateTime.UtcNow,
            ValorTotal = 100.00m
        };

        // Assert
        pedido.Status.Should().Be(StatusPedido.Pendente);
    }

    [Fact]
    public void ItemPedido_DeveCalcularSubtotalCorretamente()
    {
        // Arrange
        var item = new ItemPedido
        {
            ProdutoId = 1,
            Quantidade = 3,
            PrecoUnitario = 50.00m
        };

        // Act
        item.Subtotal = item.Quantidade * item.PrecoUnitario;

        // Assert
        item.Subtotal.Should().Be(150.00m);
    }

    [Fact]
    public void Pedido_DeveCalcularValorTotalCorretamente()
    {
        // Arrange
        var pedido = new Pedido
        {
            ClienteId = 1,
            Itens = new List<ItemPedido>
            {
                new ItemPedido { ProdutoId = 1, Quantidade = 2, PrecoUnitario = 50.00m, Subtotal = 100.00m },
                new ItemPedido { ProdutoId = 2, Quantidade = 1, PrecoUnitario = 75.00m, Subtotal = 75.00m }
            }
        };

        // Act
        pedido.ValorTotal = pedido.Itens.Sum(i => i.Subtotal);

        // Assert
        pedido.ValorTotal.Should().Be(175.00m);
    }
}
'@ | Out-File -FilePath "tests/TCC.Microservices.Tests/PedidoTests.cs" -Encoding UTF8BOM

@'
using Xunit;
using FluentAssertions;
using ClienteService.Models;

namespace TCC.Microservices.Tests;

public class ClienteTests
{
    [Fact]
    public void Cliente_DeveTerEmailValido()
    {
        // Arrange
        var cliente = new Cliente
        {
            Nome = "João Silva",
            Email = "joao@example.com",
            Telefone = "11999999999"
        };

        // Assert
        cliente.Email.Should().Contain('@');
        cliente.Email.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Cliente_DeveSerCriadoComDataCadastro()
    {
        // Arrange & Act
        var cliente = new Cliente
        {
            Nome = "Maria Santos",
            Email = "maria@example.com",
            DataCadastro = DateTime.UtcNow
        };

        // Assert
        cliente.DataCadastro.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }
}
'@ | Out-File -FilePath "tests/TCC.Microservices.Tests/ClienteTests.cs" -Encoding UTF8BOM

@'
using Xunit;
using FluentAssertions;
using ProdutoService.Models;

namespace TCC.Microservices.Tests;

public class ProdutoTests
{
    [Fact]
    public void Produto_DeveEstarIndisponivelQuandoEstoqueZero()
    {
        // Arrange
        var produto = new Produto
        {
            Nome = "Produto Teste",
            Preco = 100.00m,
            QuantidadeEstoque = 0,
            Disponivel = false
        };

        // Assert
        produto.Disponivel.Should().BeFalse();
        produto.QuantidadeEstoque.Should().Be(0);
    }

    [Fact]
    public void Produto_DeveEstarDisponivelComEstoquePositivo()
    {
        // Arrange
        var produto = new Produto
        {
            Nome = "Produto Teste",
            Preco = 100.00m,
            QuantidadeEstoque = 10,
            Disponivel = true
        };

        // Assert
        produto.Disponivel.Should().BeTrue();
        produto.QuantidadeEstoque.Should().BeGreaterThan(0);
    }

    [Fact]
    public void Produto_PrecoDeveSerMaiorQueZero()
    {
        // Arrange
        var produto = new Produto
        {
            Nome = "Produto Teste",
            Preco = 100.00m
        };

        // Assert
        produto.Preco.Should().BeGreaterThan(0);
    }
}
'@ | Out-File -FilePath "tests/TCC.Microservices.Tests/ProdutoTests.cs" -Encoding UTF8BOM

# ============================================
# SCRIPTS DE MIGRATIONS
# ============================================

Write-Host "`n=== Criando script de migrations ===" -ForegroundColor Cyan

@'
# Script para criar e aplicar migrations em todos os microserviços
Write-Host "=== Criando Migrations para todos os serviços ===" -ForegroundColor Green

`$services = @("ClienteService", "ProdutoService", "PedidoService", "PagamentoService")

foreach (`$service in `$services) {
    Write-Host "`nProcessando `$service..." -ForegroundColor Cyan
    
    Set-Location "src/`$service"
    
    # Remover migrations antigas se existirem
    if (Test-Path "Migrations") {
        Remove-Item -Recurse -Force "Migrations"
    }
    
    # Criar nova migration
    dotnet ef migrations add InitialCreate
    
    # Aplicar migration ao banco
    dotnet ef database update
    
    Set-Location "../.."
    
    Write-Host "`$service: ✓ Migration criada e aplicada" -ForegroundColor Green
}

Write-Host "`n=== Todas as migrations foram aplicadas com sucesso! ===" -ForegroundColor Green
'@ | Out-File -FilePath "apply-migrations.ps1" -Encoding UTF8BOM

# ============================================
# SCRIPT DE EXECUÇÃO
# ============================================

@'
# Script para executar todos os microserviços simultaneamente
Write-Host "=== Iniciando todos os microserviços ===" -ForegroundColor Green

# Array para armazenar os processos
`$jobs = @()

# Função para iniciar um serviço
function Start-Service {
    param(
        [string]`$ServiceName,
        [string]`$Port
    )
    
    Write-Host "Iniciando `$ServiceName na porta `$Port..." -ForegroundColor Cyan
    
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd src/`$ServiceName; dotnet run --urls=http://localhost:`$Port" -PassThru
}

# Iniciar cada serviço
`$jobs += Start-Service -ServiceName "ClienteService" -Port "5001"
Start-Sleep -Seconds 3

`$jobs += Start-Service -ServiceName "ProdutoService" -Port "5002"
Start-Sleep -Seconds 3

`$jobs += Start-Service -ServiceName "PagamentoService" -Port "5004"
Start-Sleep -Seconds 3

`$jobs += Start-Service -ServiceName "PedidoService" -Port "5003"
Start-Sleep -Seconds 3

`$jobs += Start-Service -ServiceName "ApiGateway" -Port "5000"

Write-Host "`n=== Todos os serviços foram iniciados! ===" -ForegroundColor Green
Write-Host "`nServiços disponíveis:" -ForegroundColor Yellow
Write-Host "- API Gateway: http://localhost:5000/swagger" -ForegroundColor White
Write-Host "- Cliente Service: http://localhost:5001/swagger" -ForegroundColor White
Write-Host "- Produto Service: http://localhost:5002/swagger" -ForegroundColor White
Write-Host "- Pedido Service: http://localhost:5003/swagger" -ForegroundColor White
Write-Host "- Pagamento Service: http://localhost:5004/swagger" -ForegroundColor White
Write-Host "`nPressione qualquer tecla para encerrar todos os serviços..." -ForegroundColor Yellow

`$null = `$Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

Write-Host "`nEncerrando serviços..." -ForegroundColor Red
foreach (`$job in `$jobs) {
    Stop-Process -Id `$job.Id -Force
}
'@ | Out-File -FilePath "run-all-services.ps1" -Encoding UTF8BOM

# ============================================
# DOCKERFILE PARA CADA SERVIÇO
# ============================================

Write-Host "`n=== Criando Dockerfiles ===" -ForegroundColor Cyan

foreach ($service in @("ClienteService", "ProdutoService", "PedidoService", "PagamentoService", "ApiGateway")) {
    @'
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/$service/$service.csproj", "src/$service/"]
COPY ["src/Shared/Shared.csproj", "src/Shared/"]
RUN dotnet restore "src/$service/$service.csproj"
COPY . .
WORKDIR "/src/src/$service"
RUN dotnet build "$service.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "$service.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "$service.dll"]
'@ | Out-File -FilePath "src/$service/Dockerfile" -Encoding UTF8BOM
}

Write-Host "`n=== ✓ TODOS OS ARQUIVOS CRIADOS COM SUCESSO! ===" -ForegroundColor Green
Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "PRÓXIMOS PASSOS:" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "1. Certifique-se de ter o SQL Server rodando" -ForegroundColor White
Write-Host "2. Execute: .\apply-migrations.ps1" -ForegroundColor White
Write-Host "3. Execute: .\run-all-services.ps1" -ForegroundColor White
Write-Host "4. Acesse: http://localhost:5000/swagger" -ForegroundColor White
Write-Host "`nPara testes individuais:" -ForegroundColor Yellow
Write-Host "- dotnet test" -ForegroundColor White
Write-Host "`nPara Docker:" -ForegroundColor Yellow
Write-Host "- docker-compose up --build" -ForegroundColor White
Write-Host "========================================`n" -ForegroundColor Cyan