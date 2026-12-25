using BenchmarkDotNet.Running;
using CpuTick.Benchmarks;
using CpuTick.Diagnostics;

if (args is ["--info"])
{
    MachineInfo.Print();
    return 0;
}

var runs = BenchmarkSwitcher.FromAssembly(typeof(PrimeBenchmarks).Assembly).Run(args).ToArray();
if (args.Contains("--list") || args.Contains("--help")) return 0;
return runs.Length > 0 && runs.All(run => !run.HasCriticalValidationErrors &&
    run.Reports.Length > 0 && run.Reports.All(report => report.Success)) ? 0 : 1;
