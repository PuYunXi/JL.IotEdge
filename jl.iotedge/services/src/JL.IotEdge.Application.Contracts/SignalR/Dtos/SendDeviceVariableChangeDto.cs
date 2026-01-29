using DriverPluginInterface.Dtos;

namespace JL.IotEdge.SignalR.Dtos;

public class SendDeviceVariableChangeDto
{
    public string DeviceName { get; set; }
    
    public DriverReturnValueDto Variable { get; set; }
}