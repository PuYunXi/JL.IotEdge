using JL.IotEdge.Handlers.Dtos;

namespace JL.IotEdge.Devices.Dtos;

public class DeviceEnableHandlerDto
{
    public List<HandlerDto> EnableHandlers { get; set; }
    
    public List<HandlerDto> NotEnableHandlers { get; set; }
}

 