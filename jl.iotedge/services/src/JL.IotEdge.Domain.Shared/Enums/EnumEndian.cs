using System.Text.Json.Serialization;

namespace JL.IotEdge.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EnumEndian
{
    [Display(Name = "None")] 
    None,
    
    [Display(Name = "BigEndian")]
    BigEndian,
    
    [Display(Name = "LittleEndian")] 
    LittleEndian,
    
    [Display(Name = "BigEndianSwap")]
    BigEndianSwap,
    
    [Display(Name = "LittleEndianSwap")]
    LittleEndianSwap
}