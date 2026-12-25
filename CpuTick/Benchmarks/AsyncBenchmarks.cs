using BenchmarkDotNet.Attributes;
using CpuTick.Workloads;

namespace CpuTick.Benchmarks;

[MemoryDiagnoser, ThreadingDiagnoser]
public class AsyncBenchmarks
{
    private readonly int[] _ids = Enumerable.Range(1, 16).ToArray();

    [Benchmark(Baseline = true)]
    public Task<int> Sequential() => BatchReader.Sequential(_ids);

    [Benchmark]
    public Task<int> WhenAll() => BatchReader.WhenAll(_ids);

    [Benchmark]
    public Task<int> FourAtATime() => BatchReader.Bounded(_ids);
}
