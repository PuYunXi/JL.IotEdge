namespace DriverPluginInterface.Dtos;

public class RpcInputDto
{
    public string DeviceName { get; set; }
    
    public string Method { get; set; }
    
    public string RequestId { get; set; }
    
    public Dictionary<string, object>? Params { get; set; }
}