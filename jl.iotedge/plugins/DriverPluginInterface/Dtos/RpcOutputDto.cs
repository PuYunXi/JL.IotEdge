namespace DriverPluginInterface.Dtos;

public class RpcOutputDto
{
    public RpcOutputDto()
    {
        this.IsSuccess = false;
    }
    
    public string RequestId { get; set; }
    
    public string DeviceName { get; set; }
    public bool IsSuccess { get; set; }
    
    public string Method { get; set; }
    
    public string Description { get; set; }
}