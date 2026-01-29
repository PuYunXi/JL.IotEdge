using JL.IotEdge.Enums;

namespace JL.IotEdge.Variables.Dtos;

public class VariableInputDto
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

    public string Expressions { get; set; }
    
    public EnumProtectType Access { get; set; }

}