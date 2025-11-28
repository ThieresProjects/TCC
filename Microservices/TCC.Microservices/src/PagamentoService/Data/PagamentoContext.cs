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
            entity.ToTable("Pagamento", "dbo");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Valor).HasColumnType("decimal(18,2)");
            entity.Property(e => e.MensagemErro).HasMaxLength(500);
        });
    }
}
