using Microsoft.EntityFrameworkCore;
using api.Features.Shared.Infrastructure.Contracts;

namespace api.Features.Shared.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Aquí se configurarán las entidades y relaciones cuando se agreguen
    }
}
