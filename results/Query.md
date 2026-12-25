```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
AMD Ryzen 9 5900HS with Radeon Graphics 3.55GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.401
  [Host]     : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3
  Job-XJMUZM : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3

IterationCount=10  IterationTime=300ms  LaunchCount=1
WarmupCount=3

```
| Method             | Rows | Mean      | Error      | StdDev    | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------- |----- |----------:|-----------:|----------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Tracking**           | **1**    | **143.70 μs** |  **66.048 μs** | **43.686 μs** |  **1.08** |    **0.42** |  **5.7803** |      **-** |  **48.12 KB** |        **1.00** |
| NoTracking         | 1    | 135.17 μs |  47.735 μs | 31.574 μs |  1.01 |    0.34 |  5.4795 |      - |  48.51 KB |        1.01 |
| CompiledNoTracking | 1    |  78.46 μs |   5.670 μs |  3.751 μs |  0.59 |    0.15 |  4.7275 | 0.2488 |  38.67 KB |        0.80 |
|                    |      |           |            |           |       |         |         |        |           |             |
| **Tracking**           | **100**  | **328.36 μs** | **145.874 μs** | **96.487 μs** |  **1.07** |    **0.41** | **13.0548** |      **-** | **126.15 KB** |        **1.00** |
| NoTracking         | 100  | 200.85 μs |  53.886 μs | 35.642 μs |  0.66 |    0.20 |  7.9365 |      - |  71.92 KB |        0.57 |
| CompiledNoTracking | 100  | 137.02 μs |   3.825 μs |  2.000 μs |  0.45 |    0.11 |  7.3361 | 0.4585 |  62.39 KB |        0.49 |
