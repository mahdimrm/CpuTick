using Microsoft.EntityFrameworkCore;

namespace CpuTick.Data;

internal sealed class SalesContext(DbContextOptions<SalesContext> options) : DbContext(options)
{
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder builder) =>
        builder.Entity<Sale>().HasIndex(s => new { s.CustomerId, s.Id });
}
