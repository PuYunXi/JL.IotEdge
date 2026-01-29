using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using JL.IotEdge.Enums;
using Volo.Abp.Domain.Entities;

namespace JL.IotEdge.Variables;

[Table("Variables")]
public class Variable : Entity<Guid>
{
    public Guid DeviceId { get; set; }  
    
    public uint Index { get; set; }

    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string Name { get; set; }

    [MaxLength(IotEdgeConstants.MaxDesLength)]
    public string Description { get; set; }

    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string Method { get; set; }

    [MaxLength(IotEdgeConstants.MaxCodeLength)]
    public string Address { get; set; }
    
    public EnumDataType DataType { get; set; }
    
    public EnumEndian Endian { get; set; }
    
    public EnumProtectType Access { get; set; }
    
    [NotMapped]
    public EnumVariableStatus Status { get; set; } = EnumVariableStatus.UnKnow;
 
    /// <summary>
    /// 表达式
    /// </summary>
    public string Expressions { get; set; }
    
    [NotMapped]
    public object Value { get; set; }
    
    [NotMapped]
    public object ProcessedValue { get; set; }
    
    [NotMapped]
    public object[] Values { get; set; } = new object[3];

    [NotMapped]
    public object[] ProcessedValues { get; set; } = new object[3];
    
    [NotMapped]
    public DateTime Time { get; set; }
    
    [NotMapped]
    public string Message { get; set; }

    public void EnqueueVariable(object value)
    {
        Values[2] = Values[1];
        Values[1] = Values[0];
        Values[0] = value;
    }

    public void EnqueueProcessedVariable(object value)
    {
        ProcessedValues[2] = ProcessedValues[1];
        ProcessedValues[1] = ProcessedValues[0];
        ProcessedValues[0] = value;
    }
}