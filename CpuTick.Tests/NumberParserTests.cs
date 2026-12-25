using CpuTick.Workloads;
using Xunit;

namespace CpuTick.Tests;

public class NumberParserTests
{
    [Theory]
    [InlineData("1,2,-3", 0)]
    [InlineData("2147483647,1", 2147483648L)]
    [InlineData(" 42 ", 42)]
    public void BothParsersSumSignedIntegers(string input, long expected)
    {
        Assert.Equal(expected, NumberParser.Split(input));
        Assert.Equal(expected, NumberParser.Slice(input));
    }

    [Fact]
    public void NeitherParserSilentlySkipsMissingFields()
    {
        Assert.Throws<FormatException>(() => NumberParser.Split("1,,3"));
        Assert.Throws<FormatException>(() => NumberParser.Slice("1,,3"));
    }
}
