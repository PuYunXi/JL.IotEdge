using JL.IotEdge.Enums;

namespace DriverPluginInterface.Dtos;

public class DriverReturnValueDto
{
    public DriverReturnValueDto()
    {
        this.Time = DateTime.Now;
    }

    public DriverReturnValueDto(EnumVariableStatus status)
    {
        this.Time = DateTime.Now; ;
        Status = status;
    }
    
    public DriverReturnValueDto(EnumVariableStatus status,string message)
    {
        this.Time = DateTime.Now;
        Status= status;
        this.Message = message;
    }

    public object Value { get; set; }
    public object ProcessedValue { get; set; }
    public string Message { get; set; }
    public DateTime Time { get; set; }
 
    public EnumVariableStatus Status { get; set; } = EnumVariableStatus.UnKnow;
    
    public Guid VariableId { get; set; }
}