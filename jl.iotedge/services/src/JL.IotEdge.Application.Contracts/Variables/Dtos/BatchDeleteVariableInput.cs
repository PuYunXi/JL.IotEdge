namespace JL.IotEdge.Variables.Dtos;

public class BatchDeleteVariableInput
{
    public List<Guid> Ids { get; set; }
    
    public Guid DeviceId { get; set; }
}