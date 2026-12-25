```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
AMD Ryzen 9 5900HS with Radeon Graphics 3.55GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.401
  [Host]     : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3
  Job-XJMUZM : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3

IterationCount=10  IterationTime=300ms  LaunchCount=1
WarmupCount=3

```
| Method | Fields | Mean        | Error       | StdDev      | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------- |------- |------------:|------------:|------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Split**  | **32**     |    **538.9 ns** |    **24.82 ns** |    **16.41 ns** |  **1.00** |    **0.04** |  **0.1457** |      **-** |    **1232 B** |        **1.00** |
| Slice  | 32     |    247.2 ns |    10.79 ns |     6.42 ns |  0.46 |    0.02 |       - |      - |         - |        0.00 |
|        |        |             |             |             |       |         |         |        |           |             |
| **Split**  | **4096**   | **74,341.6 ns** | **6,927.93 ns** | **4,122.70 ns** |  **1.00** |    **0.07** | **19.5455** | **7.7273** |  **163792 B** |        **1.00** |
| Slice  | 4096   | 34,633.9 ns | 1,072.83 ns |   709.61 ns |  0.47 |    0.03 |       - |      - |         - |        0.00 |
