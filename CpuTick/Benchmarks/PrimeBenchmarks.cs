using BenchmarkDotNet.Attributes;
using CpuTick.Workloads;

namespace CpuTick.Benchmarks;

[MemoryDiagnoser, ThreadingDiagnoser]
public class PrimeBenchmarks
{
    [Params(1_000, 100_000)]
    public int Limit { get; set; }

    [Benchmark(Baseline = true)]
    public int Sequential() => PrimeCounter.Sequential(Limit);

    [Benchmark]
    public int SharedCounter() => PrimeCounter.SharedCounter(Limit);

    [Benchmark]
    public int LocalCounters() => PrimeCounter.LocalCounters(Limit);
}
