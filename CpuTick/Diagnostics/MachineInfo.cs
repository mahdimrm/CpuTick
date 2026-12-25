using System.Runtime.InteropServices;

namespace CpuTick.Diagnostics;

internal static class MachineInfo
{
    internal static void Print()
    {
        Console.WriteLine($"{RuntimeInformation.OSDescription} | {RuntimeInformation.ProcessArchitecture}");
        Console.WriteLine($"{RuntimeInformation.FrameworkDescription} | {Environment.ProcessorCount} logical processors available");
        if (OperatingSystem.IsWindows()) WindowsCpu.PrintDetails();
    }
}
