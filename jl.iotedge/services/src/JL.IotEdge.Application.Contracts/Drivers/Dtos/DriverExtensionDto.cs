using Volo.Abp;

namespace JL.IotEdge.Drivers.Dtos;

public class DriverExtensionDto
{
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public string FullName { get; set; }
    
    public string Assembly { get; set; }
    
    public string Version { get; set; }
    
    public List<NameValue> Methods { get; set; }
    
    public List<ConfigDetailDto> Configs { get; set; }
}

public class ConfigDetailDto
{
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public string Type { get; set; }
    
    public string Value { get; set; }
}