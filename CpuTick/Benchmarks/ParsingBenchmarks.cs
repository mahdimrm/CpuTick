using BenchmarkDotNet.Attributes;
using CpuTick.Workloads;

namespace CpuTick.Benchmarks;

[MemoryDiagnoser]
public class ParsingBenchmarks
{
    [Params(32, 4096)]
    public int Fields { get; set; }

    private string _input = null!;

    [GlobalSetup]
    public void Setup() => _input = string.Join(',', Enumerable.Range(1, Fields));

    [Benchmark(Baseline = true)]
    public long Split() => NumberParser.Split(_input);

    [Benchmark]
    public long Slice() => NumberParser.Slice(_input);
}
