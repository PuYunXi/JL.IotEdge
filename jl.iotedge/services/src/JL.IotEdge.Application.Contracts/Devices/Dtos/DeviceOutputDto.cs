namespace JL.IotEdge.Devices.Dtos;

public class DeviceOutputDto
{
    public Guid Id { get; set; }

    public string Code { get; set; }

    public string Name { get; set; }
 
    public bool AutoStart { get; set; }

    public bool ChangeUpload { get; set; }

    public Guid DeviceGroupId { get; set; }

    public uint EnforcePeriod { get; set; }
 
    public uint CmdPeriod { get; set; }
    
    public string DriverDll { get; set; }
    
    public string DriverConfigs { get; set; }
}