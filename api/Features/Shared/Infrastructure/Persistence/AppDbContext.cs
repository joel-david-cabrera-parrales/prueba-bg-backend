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
            entity.Property(s => s.AccessToken).IsRequired().HasMaxLength(500);
            entity.Property(s => s.RefreshToken).IsRequired().HasMaxLength(500);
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
    }
}
