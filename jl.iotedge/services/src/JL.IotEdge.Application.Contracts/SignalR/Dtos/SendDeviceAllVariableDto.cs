using DriverPluginInterface.Dtos;

namespace JL.IotEdge.SignalR.Dtos;

public class SendDeviceAllVariableDto
{
    public string DeviceName { get; set; }
    
    public List<DriverReturnValueDto> Variables { get; set; }
}