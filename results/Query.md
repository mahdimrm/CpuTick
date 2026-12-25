```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
AMD Ryzen 9 5900HS with Radeon Graphics 3.55GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.401
  [Host]     : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3
  Job-XJMUZM : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3

IterationCount=10  IterationTime=300ms  LaunchCount=1
WarmupCount=3

```
| Method           | Rows | Mean      | Error     | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------------- |----- |----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| **Dapper**           | **1**    |  **11.74 μs** |  **0.824 μs** | **0.490 μs** |  **1.00** |    **0.06** | **0.2635** |   **2.33 KB** |        **1.00** |
| EfCoreNoTracking | 1    |  45.06 μs |  2.113 μs | 1.258 μs |  3.85 |    0.18 | 1.3522 |  11.27 KB |        4.84 |
|                  |      |           |           |          |       |         |        |           |             |
| **Dapper**           | **100**  |  **78.74 μs** |  **7.489 μs** | **4.954 μs** |  **1.00** |    **0.08** | **1.6367** |  **14.44 KB** |        **1.00** |
| EfCoreNoTracking | 100  | 126.65 μs | 11.107 μs | 6.610 μs |  1.61 |    0.12 | 4.2939 |   35.1 KB |        2.43 |
