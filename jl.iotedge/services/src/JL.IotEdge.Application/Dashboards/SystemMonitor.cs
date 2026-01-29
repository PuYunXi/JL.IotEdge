using System.Diagnostics;
using System.Management;

namespace JL.IotEdge.Dashboards;

public class SystemMonitor
{
    private PerformanceCounter sysCpuCounter;
    private PerformanceCounter appCpuCounter;

    private DateTime startTime;
    private ulong totalMemory = 0;
    private ulong availableMemory = 0;
    private long appMemory;

    public SystemMonitor()
    {
        InitializeCounters();
    }

    private void InitializeCounters()
    {
        var process = Process.GetCurrentProcess();
        var processName = process.ProcessName;
        //系统cpu使用率
        sysCpuCounter = new PerformanceCounter("Processor", "% Processor Time","_Total");
        //应用程序cpu使用率
        appCpuCounter = new PerformanceCounter("Process", "% Processor Time", processName);
       
        startTime = process.StartTime;
        appMemory = process.WorkingSet64;
        totalMemory = GetTotalMemorySize();
        availableMemory = GetAvailableMemorySize();
    }

    public double GetSysCpuUsage()
    {
        var cpuUsage = 0.0;

        if (sysCpuCounter == null) return cpuUsage;
        // 初始调用可能返回 0
        sysCpuCounter.NextValue();
        Thread.Sleep(1000); // 等待一秒
        cpuUsage = sysCpuCounter.NextValue();

        if (cpuUsage == 0.0)
        {
            Console.WriteLine("Performance sys counter returned 0.");
        }

        return cpuUsage;
    }
 
    public double GetAppCpuUsage()
    {
        var cpuUsage = 0.0;

        if (appCpuCounter == null) return cpuUsage;
        // 初始调用可能返回 0
        appCpuCounter.NextValue();
        Thread.Sleep(1000); // 等待一秒
        cpuUsage = appCpuCounter.NextValue();

        if (cpuUsage == 0.0)
        {
            Console.WriteLine("Performance app counter returned 0.");
        }

        return cpuUsage;
    }
    
    public double GetSysMemoryUsage()
    {
        var usage = 100.0 * (totalMemory-availableMemory)/ totalMemory;
        return usage;
    }

    public double GetAppMemoryUsage()
    {
        var usage = 100* (ulong)appMemory/ totalMemory;
        return usage;
    }

    public int GetAppMemorySize()
    {
        var size = appMemory / 1048576;
        return (int)size;
    }

    public DateTime GetAppStartTime()
    {
        return startTime;
    }

    private ulong GetTotalMemorySize()
    {
        var searcher = new ManagementObjectSearcher("select * from Win32_PhysicalMemory");

        ulong totalMemory = 0;

        foreach (ManagementObject queryObj in searcher.Get())
        {
            totalMemory += Convert.ToUInt64(queryObj["Capacity"]);
        }

        return totalMemory;
    }

    private ulong GetAvailableMemorySize()
    {
        ulong availablebytes = 0;
        ManagementClass mos = new ManagementClass("Win32_OperatingSystem");
        foreach (ManagementObject mo in mos.GetInstances())
        {
            if (mo["FreePhysicalMemory"] != null)
            {
                availablebytes = 1024 * ulong.Parse(mo["FreePhysicalMemory"].ToString());
            }
        }
        return availablebytes;
    }
}