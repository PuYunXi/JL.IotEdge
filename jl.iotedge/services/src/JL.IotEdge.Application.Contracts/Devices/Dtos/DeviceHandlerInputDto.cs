namespace JL.IotEdge.Devices.Dtos;

public class DeviceHandlerInputDto
{
    public Guid DeviceId { get; set; }
    
    public Guid HandlerId { get; set; }
    
    public string HandlerName { get; set; }
 
    public string Dll { get; set; }
}