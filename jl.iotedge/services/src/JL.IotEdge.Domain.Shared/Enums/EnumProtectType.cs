using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace JL.IotEdge.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EnumProtectType
{
    [Display(Name = "只读")]
    ReadOnly,
 
    [Display(Name = "只写")]
    WriteOnly,
    
    [Display(Name = "读写")]
    ReadWrite,
}