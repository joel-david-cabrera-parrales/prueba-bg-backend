using Microsoft.EntityFrameworkCore;
using api.Features.Auth.Infrastructure.Persistence;
using api.Features.Shared.Infrastructure.Contracts;
using api.Features.Sales.Infrastructure.Persistence;

namespace api.Features.Shared.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserOrmEntity> Users { get; set; }
    public DbSet<SessionOrmEntity> Sessions { get; set; }
    public DbSet<ProductOrmEntity> Products { get; set; }
    public DbSet<CartOrmEntity> Carts { get; set; }
    public DbSet<CartItemOrmEntity> CartItems { get; set; }
    public DbSet<OrderOrmEntity> Orders { get; set; }
    public DbSet<OrderItemOrmEntity> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserOrmEntity>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.SerialId).IsUnique();
            entity.Property(u => u.SerialId).ValueGeneratedOnAdd();
            entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
            entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(256);
        });

        modelBuilder.Entity<SessionOrmEntity>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => s.SerialId).IsUnique();
            entity.HasIndex(s => s.UserId);
            entity.HasIndex(s => s.RefreshToken).IsUnique();
            entity.Property(s => s.SerialId).ValueGeneratedOnAdd();
            entity.Property(s => s.UserId).IsRequired();
            entity.Property(s => s.AccessToken).IsRequired().HasMaxLength(2048);
            entity.Property(s => s.RefreshToken).IsRequired().HasMaxLength(2048);
        });

        modelBuilder.Entity<ProductOrmEntity>(entity =>
        {
            entity.HasKey(p => p.SerialId);
            entity.Property(p => p.SerialId).ValueGeneratedOnAdd();
            entity.HasIndex(p => p.Id).IsUnique();
            entity.HasIndex(p => p.Sku).IsUnique();
            entity.Property(p => p.Id).IsRequired();
            entity.Property(p => p.Sku).IsRequired().HasMaxLength(50);
            entity.Property(p => p.Code).IsRequired().HasMaxLength(64);
            entity.HasIndex(p => p.Code).IsUnique();
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Category).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Price).HasColumnType("numeric(18,2)");
            entity.Property(p => p.Foto).HasMaxLength(500);
        });

        modelBuilder.Entity<CartOrmEntity>(entity =>
        {
            entity.HasKey(c => c.SerialId);
            entity.Property(c => c.SerialId).ValueGeneratedOnAdd();
            entity.HasIndex(c => c.Id).IsUnique();
            entity.Property(c => c.Id).IsRequired();
            entity.Property(c => c.UserId).IsRequired().HasMaxLength(256);
            entity.HasMany(c => c.Items)
                .WithOne()
                .HasForeignKey(item => item.CartSerialId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CartItemOrmEntity>(entity =>
        {
            entity.HasKey(ci => ci.SerialId);
            entity.Property(ci => ci.SerialId).ValueGeneratedOnAdd();
            entity.Property(ci => ci.Id).IsRequired();
            entity.Property(ci => ci.ProductId).IsRequired();
            entity.Property(ci => ci.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(ci => ci.UnitPrice).HasColumnType("numeric(18,2)");
            entity.Property(ci => ci.Subtotal).HasColumnType("numeric(18,2)");
        });

        modelBuilder.Entity<OrderOrmEntity>(entity =>
        {
            entity.HasKey(o => o.SerialId);
            entity.Property(o => o.SerialId).ValueGeneratedOnAdd();
            entity.HasIndex(o => o.Id).IsUnique();
            entity.Property(o => o.Id).IsRequired();
            entity.Property(o => o.UserId).IsRequired().HasMaxLength(256);
            entity.Property(o => o.Status).IsRequired().HasMaxLength(32);
            entity.Property(o => o.Subtotal).HasColumnType("numeric(18,2)");
            entity.Property(o => o.DiscountAmount).HasColumnType("numeric(18,2)");
            entity.Property(o => o.TotalAmount).HasColumnType("numeric(18,2)");
            entity.HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(item => item.OrderSerialId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItemOrmEntity>(entity =>
        {
            entity.HasKey(oi => oi.SerialId);
            entity.Property(oi => oi.SerialId).ValueGeneratedOnAdd();
            entity.Property(oi => oi.Id).IsRequired();
            entity.Property(oi => oi.ProductId).IsRequired();
            entity.Property(oi => oi.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(oi => oi.UnitPrice).HasColumnType("numeric(18,2)");
            entity.Property(oi => oi.Subtotal).HasColumnType("numeric(18,2)");
        });
    }
}
