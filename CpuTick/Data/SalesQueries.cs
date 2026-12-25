using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CpuTick.Data;

public sealed class SalesQueries : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly SalesContext _db;

    public SalesQueries()
    {
        _connection.Open();
        var options = new DbContextOptionsBuilder<SalesContext>().UseSqlite(_connection).Options;
        _db = new SalesContext(options);
        _db.Database.EnsureCreated();
        _connection.Execute("""
            WITH RECURSIVE numbers(i) AS (
                VALUES(1) UNION ALL SELECT i + 1 FROM numbers WHERE i < 10000
            )
            INSERT INTO Sales (Id, CustomerId, Cents)
            SELECT i, i % 100, i * 31 % 10000 FROM numbers
            """);
    }

    public List<Sale> WithDapper(int customer, int take) =>
        _connection.Query<Sale>("""
            SELECT Id, CustomerId, Cents FROM Sales
            WHERE CustomerId = @customer ORDER BY Id LIMIT @take
            """, new { customer, take }).AsList();

    public List<Sale> WithEfCore(int customer, int take) =>
        _db.Sales.AsNoTracking().Where(s => s.CustomerId == customer)
            .OrderBy(s => s.Id).Take(take).ToList();

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
