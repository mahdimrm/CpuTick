using CpuTick.Data;
using Xunit;

namespace CpuTick.Tests;

public class SalesQueryTests
{
    [Theory]
    [InlineData(42, 1)]
    [InlineData(42, 100)]
    [InlineData(999, 0)]
    public void EveryStrategyReturnsTheRequestedRowsInIdOrder(int customer, int expected)
    {
        using var queries = new SalesQueries();
        int take = Math.Max(1, expected);
        var rows = Enumerable.Range(1, 10_000).Where(id => id % 100 == customer)
            .Take(take).Select(id => (id, customer, id * 31 % 10_000)).ToArray();
        Assert.Equal(expected, rows.Length);
        foreach (var result in new[]
        {
            queries.Tracking(customer, take),
            queries.NoTracking(customer, take),
            queries.CompiledNoTracking(customer, take)
        })
        {
            Assert.Equal(rows, result.Select(s => (s.Id, s.CustomerId, s.Cents)));
        }
    }
}
