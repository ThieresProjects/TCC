// ============================================================
// src/Shared/Database/RestaurantDbContext.cs
// ============================================================
using Microsoft.EntityFrameworkCore;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.Shared.Database;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options)
        : base(options) { }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<ItemPedido> ItensPedido { get; set; }
    public DbSet<Pagamento> Pagamentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Telefone).HasMaxLength(20);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Produto
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Descricao).HasMaxLength(500);
            entity.Property(e => e.Preco).HasColumnType("decimal(10,2)");
        });

        // Pedido
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ValorTotal).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Observacoes).HasMaxLength(500);
            entity.HasOne(e => e.Cliente)
                .WithMany()
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PedidoItem
        modelBuilder.Entity<ItemPedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PrecoUnitario).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10,2)");
            entity.HasOne(e => e.Pedido)
                .WithMany(o => o.Itens)
                .HasForeignKey(e => e.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Produto)
                .WithMany()
                .HasForeignKey(e => e.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Pagamento
        modelBuilder.Entity<Pagamento>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Valor).HasColumnType("decimal(10,2)");
            entity.HasOne(e => e.Pedido)
                .WithOne(o => o.Pagamento)
                .HasForeignKey<Pagamento>(e => e.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed Data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente
            {
                Id = 1,
                Nome = "João Silva",
                Email = "joao@email.com",
                Telefone = "11999999999",
                DataCadastro = new DateTime(2024, 1, 1)
            },
            new Cliente
            {
                Id = 2,
                Nome = "Maria Santos",
                Email = "maria@email.com",
                Telefone = "11988888888",
                DataCadastro = new DateTime(2024, 1, 1)
            }
        );

        modelBuilder.Entity<Produto>().HasData(
            new Produto
            {
                Id = 1,
                Nome = "Pizza Margherita",
                Descricao = "Molho, mussarela e manjericão",
                Preco = 45.90m,
                QuantidadeEstoque = 50,
                Disponivel = true
            },
            new Produto
            {
                Id = 2,
                Nome = "Pizza Calabresa",
                Descricao = "Molho, mussarela e calabresa",
                Preco = 49.90m,
                QuantidadeEstoque = 40,
                Disponivel = true
            },
            new Produto
            {
                Id = 3,
                Nome = "Refrigerante 2L",
                Descricao = "Coca-Cola 2 litros",
                Preco = 12.00m,
                QuantidadeEstoque = 100,
                Disponivel = true
            },
            new Produto
            {
                Id = 4,
                Nome = "Batata Frita",
                Descricao = "Porção grande",
                Preco = 25.00m,
                QuantidadeEstoque = 30,
                Disponivel = true
            }
        );
    }
}