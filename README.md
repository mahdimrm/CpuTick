# CpuTick · .NET performance lab

When does parallelism start paying for itself? CpuTick began with a stopwatch around a parallel prime counter. This lab keeps that workload and compares three ways to count the same primes. It also measures allocation costs, concurrent waits, and database reads with BenchmarkDotNet on .NET 10.

## One result that changed with input size

| Count primes below | Sequential | Shared atomic counter | Worker-local counters |
| ---: | ---: | ---: | ---: |
| 1,000 | **3.15 µs** | 8.75 µs | 8.24 µs |
| 100,000 | 2,058 µs | 395 µs | **338 µs** |

For the smaller range, distributing the work cost more than it saved. At 100,000 the worker-local version finished about six times faster than the sequential loop on this machine. It combines partial counts once per worker instead of updating a shared counter for each prime. These two samples don't locate the crossover point.

[Prime counter implementation](CpuTick/Workloads/PrimeCounter.cs) · [Measurements and variability](results/Prime.md)

## Reproduce the experiment

Install the .NET 10 SDK. Run from the repository root in Release mode with other workloads idle.

```sh
dotnet test -c Release
dotnet run --project CpuTick -c Release -- --info
dotnet run --project CpuTick -c Release -- --list flat
dotnet run --project CpuTick -c Release -- --filter "*PrimeBenchmarks*"
```

To repeat the shorter run used for the reports, use the following command.

```sh
dotnet run --project CpuTick -c Release -- --filter "*" --job short --iterationCount 10 --iterationTime 300 --exporters json
```

BenchmarkDotNet writes CSV, JSON, HTML and Markdown to `BenchmarkDotNet.Artifacts/results/`. The checked-in reports come from one Linux machine with a Ryzen 9 5900HS and .NET 10.0.12. The process ran at normal scheduling priority. Timing depends on CPU frequency, runtime, power settings and background load. Compare methods within a run and inspect the error column before drawing conclusions.

## Three more experiments

| Question | Setup | Observation on this machine |
| --- | --- | --- |
| [Can parsing avoid temporary strings?](results/Parsing.md) | Sum the same 4,096 comma-separated integers with `Split` and span slices. | `Split` allocated 163,792 bytes per operation. The span version had no measured managed allocation. |
| [How much can independent waits overlap?](results/Async.md) | Run 16 simulated 5 ms waits sequentially, four at a time, or all together. | Mean elapsed times were 127.6, 31.9 and 8.0 ms. Timer resolution and scheduling affect the result. A real service would also impose capacity limits. |
| [Which EF Core read strategy fits the request?](results/Query.md) | Compare tracking, no-tracking and compiled no-tracking queries. | For 100 rows, allocation fell from 126.15 KB to 71.92 KB and 62.39 KB respectively. Timing varied across iterations, especially for tracking. |

## Choosing an implementation

- Keep small CPU workloads sequential. Before parallelizing a hot path, measure the realistic input range and reduce shared writes inside the loop.
- Prefer slices when a parser only needs to read fields. Keep the simpler split operation when the caller actually needs individual strings.
- Set an explicit concurrency budget for calls to a downstream service. Choose it from connection limits and measured latency under load. A timer benchmark cannot choose that limit for you.
- Use tracking when changes will be saved. For read-only requests, start with a bounded, ordered no-tracking query. Consider a compiled query only when the query shape is stable and profiling shows that query overhead matters.

## How the comparisons stay fair

- [Benchmark classes](CpuTick/Benchmarks) specify inputs, baselines, diagnostics and setup. [Workloads](CpuTick/Workloads) contain the operations being timed.
- [Database setup](CpuTick/Data/SalesQueries.cs) seeds 10,000 rows outside the timed methods. All three paths create a fresh context per invocation, reuse an open connection, filter the same indexed customer and return materialized lists. This prevents tracked rows from leaking across iterations. The SQLite results exclude network latency. Warmup excludes first-use startup costs.
- [Correctness tests](CpuTick.Tests) check known prime counts, parsing failures, completed batches and row-by-row query equivalence.
- [CI](.github/workflows/lab.yml) runs tests and a dry run on Windows and Linux. A manual workflow run also exports benchmark reports. The dry run catches broken cases without treating noisy hosted-runner timings as performance thresholds.
