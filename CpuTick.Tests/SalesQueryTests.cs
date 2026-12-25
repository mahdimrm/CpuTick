using CpuTick.Data;
using Xunit;

namespace CpuTick.Tests;

public class SalesQueryTests
{
    [Theory]
    [InlineData(42, 1)]
    [InlineData(42, 100)]
    [InlineData(999, 0)]
    public void BothQueriesMaterializeTheSameOrderedRows(int customer, int expected)
    {
        using var queries = new SalesQueries();
        int take = Math.Max(1, expected);
        var dapper = queries.WithDapper(customer, take);
        var ef = queries.WithEfCore(customer, take);
        Assert.Equal(expected, dapper.Count);
        Assert.Equal(dapper.Select(s => (s.Id, s.CustomerId, s.Cents)),
                     ef.Select(s => (s.Id, s.CustomerId, s.Cents)));
        Assert.All(ef, s => Assert.Equal(customer, s.CustomerId));
        Assert.Equal(ef.OrderBy(s => s.Id), ef);
    }
}
