// ============================================================
// src/Shared/Database/RestaurantDbContext.cs
// ============================================================
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.Shared.Database;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options)
        : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Customer
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
        });

        // Order
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // OrderItem
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10,2)");
            entity.HasOne(e => e.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
            entity.HasOne(e => e.Order)
                .WithOne(o => o.Payment)
                .HasForeignKey<Payment>(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed Data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new Customer
            {
                Id = 1,
                Name = "João Silva",
                Email = "joao@email.com",
                Phone = "11999999999",
                CreatedAt = new DateTime(2024, 1, 1)
            },
            new Customer
            {
                Id = 2,
                Name = "Maria Santos",
                Email = "maria@email.com",
                Phone = "11988888888",
                CreatedAt = new DateTime(2024, 1, 1)
            }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Pizza Margherita",
                Description = "Molho, mussarela e manjericão",
                Price = 45.90m,
                StockQuantity = 50,
                IsAvailable = true
            },
            new Product
            {
                Id = 2,
                Name = "Pizza Calabresa",
                Description = "Molho, mussarela e calabresa",
                Price = 49.90m,
                StockQuantity = 40,
                IsAvailable = true
            },
            new Product
            {
                Id = 3,
                Name = "Refrigerante 2L",
                Description = "Coca-Cola 2 litros",
                Price = 12.00m,
                StockQuantity = 100,
                IsAvailable = true
            },
            new Product
            {
                Id = 4,
                Name = "Batata Frita",
                Description = "Porção grande",
                Price = 25.00m,
                StockQuantity = 30,
                IsAvailable = true
            }
        );
    }
}