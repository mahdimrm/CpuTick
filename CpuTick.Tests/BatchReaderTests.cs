using CpuTick.Workloads;
using Xunit;

namespace CpuTick.Tests;

public class BatchReaderTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    public async Task EachStrategyReturnsTheWholeBatch(int size)
    {
        var ids = Enumerable.Range(1, size).ToArray();
        Assert.Equal(ids.Sum(), await BatchReader.Sequential(ids));
        Assert.Equal(ids.Sum(), await BatchReader.WhenAll(ids));
        Assert.Equal(ids.Sum(), await BatchReader.Bounded(ids));
    }
}
