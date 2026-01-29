namespace JL.IotEdge.Dashboards.Dtos;

public class SystemInfoDto
{
    public int SystemCpuUsage { get; set; }
    
    public int SystemMemoryUsage { get; set; }

    public int ApplicationMemoryUsage { get; set; }
    
    public string ApplicationRunTime { get; set; }
    
    public int ApplicationMemorySize { get; set; }
    
    public int ApplicationCpuUsage { get; set; }
}