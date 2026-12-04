using Microsoft.EntityFrameworkCore;

namespace TajamarConnect.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Las entidades se registrarán aquí únicamente tras aprobarse en specs/domain/entities.md
    }
}
