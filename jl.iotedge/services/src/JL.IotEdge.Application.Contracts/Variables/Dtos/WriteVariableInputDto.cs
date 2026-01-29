namespace JL.IotEdge.Variables.Dtos;

public class WriteVariableInputDto
{
    public Guid DeviceId { get; set; }
    
    public Guid VariableId { get; set; }
    
    public string VariableName { get; set; }
    
    public string RawValue { get; set; }
}