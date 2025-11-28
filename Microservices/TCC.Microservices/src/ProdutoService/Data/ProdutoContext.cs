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
            entity.ToTable("Produto", "dbo");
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
