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
    public List<Sale> Dapper() => _queries.WithDapper(42, Rows);

    [Benchmark]
    public List<Sale> EfCoreNoTracking() => _queries.WithEfCore(42, Rows);

    [GlobalCleanup]
    public void Cleanup() => _queries.Dispose();
}
