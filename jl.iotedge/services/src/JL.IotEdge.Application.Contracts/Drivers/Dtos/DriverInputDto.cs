namespace JL.IotEdge.Drivers.Dtos;

public class DriverInputDto
{
    public Guid Id { get; set; }
    
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public string Dll { get; set; }
    
    public string Assembly { get; set; }
    
    public string Methods { get; set; }
}