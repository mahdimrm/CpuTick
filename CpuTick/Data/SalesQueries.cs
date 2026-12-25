using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CpuTick.Data;

public sealed class SalesQueries : IDisposable
{
    private static readonly Func<SalesContext, int, int, IEnumerable<Sale>> CompiledRead =
        EF.CompileQuery((SalesContext db, int customerId, int count) =>
            db.Sales.AsNoTracking().Where(s => s.CustomerId == customerId)
                .OrderBy(s => s.Id).Take(count));

    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly DbContextOptions<SalesContext> _options;

    public SalesQueries()
    {
        _connection.Open();
        _options = new DbContextOptionsBuilder<SalesContext>().UseSqlite(_connection).Options;
        using var db = new SalesContext(_options);
        db.Database.EnsureCreated();
        db.Sales.AddRange(Enumerable.Range(1, 10_000).Select(id =>
            new Sale { Id = id, CustomerId = id % 100, Cents = id * 31 % 10_000 }));
        db.SaveChanges();
    }

    public List<Sale> Tracking(int customer, int take)
    {
        using var db = new SalesContext(_options);
        return ForCustomer(db.Sales, customer, take).ToList();
    }

    public List<Sale> NoTracking(int customer, int take)
    {
        using var db = new SalesContext(_options);
        return ForCustomer(db.Sales.AsNoTracking(), customer, take).ToList();
    }

    public List<Sale> CompiledNoTracking(int customer, int take)
    {
        using var db = new SalesContext(_options);
        return CompiledRead(db, customer, take).ToList();
    }

    private static IQueryable<Sale> ForCustomer(IQueryable<Sale> sales, int customer, int take) =>
        sales.Where(s => s.CustomerId == customer).OrderBy(s => s.Id).Take(take);

    public void Dispose() => _connection.Dispose();
}
