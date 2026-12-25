namespace CpuTick.Workloads;

public static class BatchReader
{
    // A timer isolates scheduling overhead from network variability.
    private static async Task<int> ReadAsync(int id)
    {
        await Task.Delay(5);
        return id;
    }

    public static async Task<int> Sequential(int[] ids)
    {
        int total = 0;
        foreach (var id in ids) total += await ReadAsync(id);
        return total;
    }

    public static async Task<int> WhenAll(int[] ids)
    {
        var results = await Task.WhenAll(ids.Select(ReadAsync));
        return results.Sum();
    }

    public static async Task<int> Bounded(int[] ids)
    {
        int total = 0;
        var options = new ParallelOptions { MaxDegreeOfParallelism = 4 };
        await Parallel.ForEachAsync(ids, options, async (id, _) =>
        {
            int value = await ReadAsync(id);
            Interlocked.Add(ref total, value);
        });
        return total;
    }
}
