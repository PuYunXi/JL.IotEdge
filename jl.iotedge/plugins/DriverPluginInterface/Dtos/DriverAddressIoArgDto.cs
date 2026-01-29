using JL.IotEdge.Enums;

namespace DriverPluginInterface.Dtos;

public class DriverAddressIoArgDto
{
    public Guid ID { get; set; }
    public string Address { get; set; }
    public object Value { get; set; }
    public EnumDataType ValueType { get; set; }
    public EnumEndian EndianType { get; set; }
    
    public override string ToString()
    {
        return $"变量ID:{ID},Address:{Address},Value:{Value},ValueType:{ValueType},Endian:{EndianType}";
    }
}