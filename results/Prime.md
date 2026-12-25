```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
AMD Ryzen 9 5900HS with Radeon Graphics 3.55GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.401
  [Host]     : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3
  Job-XJMUZM : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3

IterationCount=10  IterationTime=300ms  LaunchCount=1
WarmupCount=3

```
| Method        | Limit  | Mean         | Error      | StdDev     | Ratio | RatioSD | Gen0   | Completed Work Items | Lock Contentions | Allocated | Alloc Ratio |
|-------------- |------- |-------------:|-----------:|-----------:|------:|--------:|-------:|---------------------:|-----------------:|----------:|------------:|
| **Sequential**    | **1000**   |     **3.150 μs** |  **0.0192 μs** |  **0.0127 μs** |  **1.00** |    **0.01** |      **-** |                    **-** |                **-** |         **-** |          **NA** |
| SharedCounter | 1000   |     8.752 μs |  0.1886 μs |  0.1247 μs |  2.78 |    0.04 | 0.5165 |              11.4134 |           0.0000 |    4424 B |          NA |
| LocalCounters | 1000   |     8.235 μs |  0.1142 μs |  0.0597 μs |  2.61 |    0.02 | 0.5616 |              10.4906 |                - |    4772 B |          NA |
|               |        |              |            |            |       |         |        |                      |                  |           |             |
| **Sequential**    | **100000** | **2,058.200 μs** | **79.8194 μs** | **52.7956 μs** |  **1.00** |    **0.03** |      **-** |                    **-** |                **-** |         **-** |          **NA** |
| SharedCounter | 100000 |   394.823 μs | 26.6714 μs | 17.6415 μs |  0.19 |    0.01 |      - |              13.3188 |                - |    4507 B |          NA |
| LocalCounters | 100000 |   337.623 μs | 21.6154 μs | 14.2973 μs |  0.16 |    0.01 |      - |              10.9225 |           0.0023 |    4598 B |          NA |
