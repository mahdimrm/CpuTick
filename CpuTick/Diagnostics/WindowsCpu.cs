using System.Diagnostics;
using System.Management;
using System.Runtime.Versioning;

namespace CpuTick.Diagnostics;

[SupportedOSPlatform("windows")]
internal static class WindowsCpu
{
    internal static void PrintDetails()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT Name, NumberOfCores, MaxClockSpeed, L2CacheSize, L3CacheSize FROM Win32_Processor");
            using var processors = searcher.Get();
            foreach (ManagementObject cpu in processors)
            {
                using (cpu)
                {
                    Console.WriteLine($"{cpu["Name"]} | {cpu["NumberOfCores"]} cores | max {cpu["MaxClockSpeed"]} MHz");
                    Console.WriteLine($"L2: {cpu["L2CacheSize"]} KB | L3: {cpu["L3CacheSize"]} KB");
                }
            }

            using var counter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            counter.NextValue();
            Thread.Sleep(1000);
            Console.WriteLine($"Current CPU load: {counter.NextValue():F1}%");
        }
        catch (Exception ex) when (ex is ManagementException or UnauthorizedAccessException or
                                   InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            Console.Error.WriteLine($"Windows processor details unavailable: {ex.Message}");
        }
    }
}
