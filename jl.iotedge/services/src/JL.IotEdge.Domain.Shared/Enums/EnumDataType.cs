using System.ComponentModel;
using System.Text.Json.Serialization;

namespace JL.IotEdge.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EnumDataType
{
    [Display(Name="位")]
    Bit=0,

    [Display(Name="布尔")]
    Bool=1,

    [Display(Name="无符号字节")]
    UByte=2,

    [Display(Name="有符号字节")]
    Byte=3,

    [Display(Name="无符号16位整数")]
    UInt16=4,

    [Display(Name="有符号16位整数")]
    Int16=5,

    [Display(Name="16位BCD码")]
    Bcd16=6,

    [Display(Name="无符号32位整数")]
    UInt32=7,

    [Display(Name="有符号32位整数")]
    Int32=8,

    [Display(Name="单精度浮点数")]
    Float=9,

    [Display(Name="32位BCD码")]
    Bcd32=10,

    [Display(Name="无符号64位整数")]
    UInt64=11,

    [Display(Name="有符号64位整数")]
    Int64=12,

    [Display(Name="双精度浮点数")]
    Double=13,

    [Display(Name="ASCII字符串")]
    Ascii=14,

    [Display(Name="UTF-8字符串")]
    Utf8=15,

    [Display(Name="日期时间")]
    DateTime=16,

    [Display(Name="毫秒时间戳")]
    TimeStampMs=17,

    [Display(Name="秒时间戳")]
    TimeStampS=18,
    
    [Display(Name="GB2312字符串")]
    Gb2312=19,
    
    [Display(Name="任意类型")]
    Any=20
}