```

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
AMD Ryzen 9 5900HS with Radeon Graphics 3.55GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.401
  [Host]     : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3
  Job-XJMUZM : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v3

IterationCount=10  IterationTime=300ms  LaunchCount=1
WarmupCount=3

```
| Method      | Mean       | Error     | StdDev    | Ratio | Completed Work Items | Lock Contentions | Allocated | Alloc Ratio |
|------------ |-----------:|----------:|----------:|------:|---------------------:|-----------------:|----------:|------------:|
| Sequential  | 127.561 ms | 0.3657 ms | 0.2419 ms |  1.00 |              16.0000 |                - |    4.3 KB |        1.00 |
| WhenAll     |   7.966 ms | 0.0433 ms | 0.0258 ms |  0.06 |              16.0000 |                - |   4.98 KB |        1.16 |
| FourAtATime |  31.903 ms | 0.0981 ms | 0.0649 ms |  0.25 |              20.0000 |                - |   6.86 KB |        1.59 |
