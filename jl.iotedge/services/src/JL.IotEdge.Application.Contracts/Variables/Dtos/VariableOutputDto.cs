using System.ComponentModel.DataAnnotations;
using JL.IotEdge.Enums;

namespace JL.IotEdge.Variables.Dtos;

public class VariableOutputDto
{
    public Guid Id { get; set; }
    
    public Guid DeviceId { get; set; }  
    
    public uint Index { get; set; }
    
    public string Name { get; set; }
    
    public string Description { get; set; }

    public string Method { get; set; }
    
    public string Address { get; set; }

    public EnumDataType DataType { get; set; }
 
    public EnumEndian Endian { get; set; }
    
    public EnumProtectType Access { get; set; }

    public bool IsTrigger { get; set; }
 
    public string Expressions { get; set; }

    public object Value { get; set; }
 
    public object ProcessedValue { get; set; }
    
    public EnumVariableStatus Status { get; set; } = EnumVariableStatus.UnKnow;
 
    public DateTime Timestamp { get; set; }
    
    public string Message { get; set; }

}