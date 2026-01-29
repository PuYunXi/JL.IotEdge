namespace JL.IotEdge.Variables.Dtos;

public class DeviceVariableExportDto
{
    public string DeviceName { get; set; }
    
    public List<VariableOutputDto> Variables { get; set; } = [];
}