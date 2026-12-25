using CpuTick.Workloads;
using Xunit;

namespace CpuTick.Tests;

public class PrimeCounterTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 0)]
    [InlineData(3, 1)]
    [InlineData(1000, 168)]
    [InlineData(100000, 9592)]
    public void CountIsExclusive(int limit, int expected)
    {
        Assert.Equal(expected, PrimeCounter.Sequential(limit));
        Assert.Equal(expected, PrimeCounter.SharedCounter(limit));
        Assert.Equal(expected, PrimeCounter.LocalCounters(limit));
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(49, false)]
    [InlineData(97, true)]
    public void ChecksDivisorsThroughTheSquareRoot(int value, bool expected) =>
        Assert.Equal(expected, PrimeCounter.IsPrime(value));
}
