using BenchmarkDotNet.Attributes;
using CpuTick.Data;

namespace CpuTick.Benchmarks;

[MemoryDiagnoser]
public class QueryBenchmarks
{
    [Params(1, 100)]
    public int Rows { get; set; }

    private SalesQueries _queries = null!;

    [GlobalSetup]
    public void Setup() => _queries = new SalesQueries();

    [Benchmark(Baseline = true)]
    public List<Sale> Tracking() => _queries.Tracking(42, Rows);

    [Benchmark]
    public List<Sale> NoTracking() => _queries.NoTracking(42, Rows);

    [Benchmark]
    public List<Sale> CompiledNoTracking() => _queries.CompiledNoTracking(42, Rows);

    [GlobalCleanup]
    public void Cleanup() => _queries.Dispose();
}
