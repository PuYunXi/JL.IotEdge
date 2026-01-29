using System.Text.Json.Serialization;

namespace JL.IotEdge.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EnumVariableStatus
{
    Good=0,
    AddressError,
    MethodError,
    ExpressionError,
    Bad,
    UnKnow,
}