namespace JL.IotEdge.Drivers.Dtos;

public class DriverOutputDto
{
    public Guid Id { get; set; }
    
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public string Dll { get; set; }
    
    public string Version { get; set; }
    
    public string FullName { get; set; }
    
    public string Assembly { get; set; }
    
    public string Configs { get; set; }
    
    public string Methods { get; set; }
    
    public DateTime UploadTime { get; set; }

}