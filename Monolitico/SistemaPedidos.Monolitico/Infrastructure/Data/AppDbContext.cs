using Microsoft.EntityFrameworkCore;
using SistemaPedidos.Monolitico.Domain.Entities;
using SistemaPedidos.Monolitico.Domain.Enums;

namespace SistemaPedidos.Monolitico.Infrastructure.Data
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
                entity.ToTable("Cliente", "dbo");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Telefone).HasMaxLength(20);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Produto
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.ToTable("Produto", "dbo");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Descricao).HasMaxLength(500);
                entity.Property(e => e.Preco).HasColumnType("decimal(18,2)");
            });

            // Pedido
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.ToTable("Pedido", "dbo");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ValorTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Observacoes).HasMaxLength(500);

                entity.Property(e => e.Status)
        .HasColumnName("Status")
        .HasColumnType("nvarchar(20)")
        .HasMaxLength(20)
        .HasDefaultValue(StatusPedido.Pendente); // ⬅ Deve ser um valor permitido pelo CHECK

                entity.HasOne(e => e.Cliente)
                    .WithMany(c => c.Pedidos)
                    .HasForeignKey(e => e.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ItemPedido
            modelBuilder.Entity<ItemPedido>(entity =>
            {
                entity.ToTable("ItemPedido", "dbo");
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
                entity.ToTable("Pagamento", "dbo");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Valor).HasColumnType("decimal(18,2)");

                entity.Property(e => e.Tipo)
.HasColumnName("Tipo")
.HasColumnType("nvarchar(20)")
.HasMaxLength(20)
.HasDefaultValue(TipoPagamento.PIX); // ⬅ Deve ser um valor permitido pelo CHECK

                entity.Property(e => e.Status)
.HasColumnName("Status")
.HasColumnType("nvarchar(20)")
.HasMaxLength(20)
.HasDefaultValue(StatusPagamento.Aguardando); // ⬅ Deve ser um valor permitido pelo CHECK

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
