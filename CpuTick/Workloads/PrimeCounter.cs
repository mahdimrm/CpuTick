namespace CpuTick.Workloads;

public static class PrimeCounter
{
    public static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number % 2 == 0) return number == 2;
        for (int divisor = 3; (long)divisor * divisor <= number; divisor += 2)
            if (number % divisor == 0) return false;
        return true;
    }

    public static int Sequential(int limit)
    {
        int count = 0;
        for (int i = 2; i < limit; i++)
            if (IsPrime(i)) count++;
        return count;
    }

    public static int SharedCounter(int limit)
    {
        int count = 0;
        Parallel.For(2, limit, i =>
        {
            if (IsPrime(i)) Interlocked.Increment(ref count);
        });
        return count;
    }

    public static int LocalCounters(int limit)
    {
        int count = 0;
        Parallel.For(2, limit, () => 0,
            (i, _, local) => IsPrime(i) ? local + 1 : local,
            local => Interlocked.Add(ref count, local));
        return count;
    }
}
