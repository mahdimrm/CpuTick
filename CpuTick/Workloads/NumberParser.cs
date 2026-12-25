using System.Globalization;

namespace CpuTick.Workloads;

public static class NumberParser
{
    public static long Split(string input)
    {
        long sum = 0;
        foreach (var token in input.Split(','))
            sum += int.Parse(token, CultureInfo.InvariantCulture);
        return sum;
    }

    public static long Slice(string input)
    {
        long sum = 0;
        var span = input.AsSpan();
        foreach (var range in span.Split(','))
            sum += int.Parse(span[range], CultureInfo.InvariantCulture);
        return sum;
    }
}
