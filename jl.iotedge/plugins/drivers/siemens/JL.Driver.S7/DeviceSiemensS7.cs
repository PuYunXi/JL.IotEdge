using System.Text;
using DriverPluginInterface;
using DriverPluginInterface.Attributes;
using DriverPluginInterface.Dtos;
using JL.IotEdge.Enums;
using Microsoft.Extensions.Logging;
using S7.Net;
using S7.Net.Types;
using static System.Int32;

namespace JL.Driver.S7
{
    [DriverSupport("1500")]
    [DriverSupport("1200")]
    [DriverSupport("400")]
    [DriverSupport("300")]
    [DriverSupport("200")]
    [DriverSupport("200Smart")]
    [DriverInfo("SiemensS7" ,"SiemensS7协议驱动","Copyright©2025 JHI.CC All rights reserved.")]
    public class DeviceSiemensS7: IDriver
    {
        [ConfigParameter("设备Id","")] 
        public string DeviceId { get; set; }
        
        [ConfigParameter("PLC类型","S71200")]
        public CpuType CpuType { get; set; } = CpuType.S71200;

        [ConfigParameter("IP地址","127.0.0.1")]
        public string IpAddress { get; set; } = "127.0.0.1";

        [ConfigParameter("端口号","102")]
        public int Port { get; set; } = 102;

        [ConfigParameter("Rack","0")]
        public short Rack { get; set; } = 0;

        [ConfigParameter("Slot","0")] 
        public short Slot { get; set; } = 0;

        [ConfigParameter("超时时间ms","3000")]
        public int Timeout { get; set; } = 3000;

        [ConfigParameter("最小通讯周期ms","3000")] 
        public uint MinPeriod { get; set; } = 3000;
 
        private Plc? _plc;

        public ILogger Logger { get; set; }
 
        private readonly string _device;
 
        public bool IsConnected => _plc is { IsConnected: true };
 
        public DeviceSiemensS7(string device, ILogger logger)
        {
            _device = device;
            Logger = logger;
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Logger.LogInformation("Device:[{@a}] Driver Create", _device);
        }
 
        public bool Connect()
        {
            try
            {
                Logger.LogDebug("Device:[{@a}] Driver connect", _device);

                _plc = new Plc(CpuType, IpAddress, Port, Rack, Slot);
                _plc.ReadTimeout = Timeout;
                _plc.WriteTimeout = Timeout;
                _plc.Open();
            }
            catch (Exception ex)
            {
                Logger.LogDebug("Device:[{@a}] Driver connect failed", _device);
                return false;
            }

            return IsConnected;
        }

        public bool Close()
        {
            try
            {
                Logger.LogDebug("Device:[{@a}] Driver close", _device);
                _plc?.Close();
                return !IsConnected;
            }
            catch (Exception ex)
            {
                Logger.LogDebug("Device:[{@a}] Driver close failed", _device);
                return false;
            }
        }

        [Method("西门子PLC标准地址读取", description: "读西门子PLC标准地址")]
        public DriverReturnValueDto Read(DriverAddressIoArgDto ioArg)
        {
            var encodeArr = System.Text.Encoding.GetEncodings();
            var ret = new DriverReturnValueDto { Status  = EnumVariableStatus .Good };

            if (_plc is { IsConnected: true })
            {
                try
                {
                    if (ioArg.ValueType == EnumDataType.Ascii  || ioArg.ValueType == EnumDataType.Utf8 || ioArg.ValueType == EnumDataType.Gb2312)
                    {
                        var str = string.Empty;
                        var dataItem = DataItem.FromAddress(ioArg.Address);
                        var head = _plc.ReadBytes(dataItem.DataType, dataItem.DB, dataItem.StartByteAdr, 2);
                        var strBytes = _plc.ReadBytes(dataItem.DataType, dataItem.DB, dataItem.StartByteAdr + 2, head[1]);
                        var strRaw = GetString(ioArg.ValueType, strBytes);
                        
                        ret.Value = strRaw;

                    }
                    else
                        ret.Value = _plc.Read(ioArg.Address);
                    if (ioArg.ValueType == EnumDataType.Float)
                    {
                        var buffer = new byte[4];

                        buffer[3] = (byte)((uint)ret.Value >> 24);
                        buffer[2] = (byte)((uint)ret.Value >> 16);
                        buffer[1] = (byte)((uint)ret.Value >> 8);
                        buffer[0] = (byte)((uint)ret.Value >> 0);
                        ret.Value = BitConverter.ToSingle(buffer, 0);
                    }
                }
                catch (Exception ex)
                {
                    ret.Status  = EnumVariableStatus.Bad;
                    ret.Message = $"读取失败,{ex.Message}";
                }
            }
            else
            {
                ret.Status = EnumVariableStatus.Bad;
                ret.Message = "连接失败";
            }

            return ret;
        }
        
        /// <summary>
        /// 读字符串
        /// </summary>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        [Method("西门子字节字符串读取", description: "DB10.DBW6,10  即开始地址，字节长度")]
        public DriverReturnValueDto ReadByteString(DriverAddressIoArgDto ioArg)
        {
            var ret = new DriverReturnValueDto { Status  = EnumVariableStatus.Good };

            if (_plc != null && _plc.IsConnected)
            {
                var str = string.Empty;
                try
                {
                    var arrParams = ioArg.Address.Trim().Split(',');
                    if (arrParams.Length == 2)
                    {
                        var dataItemitem = DataItem.FromAddress(arrParams[0]);
                        int.TryParse(arrParams[1], out var length);

                        var data = _plc.ReadBytes(dataItemitem.DataType, dataItemitem.DB, dataItemitem.StartByteAdr, length);
                        var strRaw = Encoding.ASCII.GetString(data).TrimEnd(new char[] { '\0' });
                        if (strRaw.Any())
                        {
                            foreach (var chart in strRaw)
                            {
                                if (chart >= 0x20 && chart <= 0x7E)
                                    str += chart;
                            }
                        }
                    }
                    else
                        ret.Status  = EnumVariableStatus.AddressError;
                    ret.Value = str;
                }
                catch (Exception ex)
                {
                    ret.Status = EnumVariableStatus.Bad;
                    ret.Message = $"读取失败:{ex.Message}";
                }
            }
            else
            {
                ret.Status = EnumVariableStatus.Bad;
                ret.Message = "连接失败";
            }

            return ret;
        }

        public async Task<RpcOutputDto> WriteAsync(string requestId, string method, DriverAddressIoArgDto ioArg)
        {
            var rpcResponse = new RpcOutputDto() { IsSuccess = false };
            try
            {
                if (!IsConnected)
                    rpcResponse.Description = "设备连接已断开";
                else
                {
                    object? toWrite = null;
                    switch (ioArg.ValueType)
                    {
                        case EnumDataType.Bit:
                        case EnumDataType.Bool:
                            toWrite = ioArg.Value.ToString()?.ToLower() == "true" ||
                                      ioArg.Value.ToString()?.ToLower() == "1";
                            break;
                        case EnumDataType.UByte:
                            toWrite = byte.Parse(ioArg.Value.ToString() ?? string.Empty);
                            break;
                        case EnumDataType.Byte:
                            toWrite = sbyte.Parse(ioArg.Value.ToString()?? string.Empty);
                            break;
                        case EnumDataType.UInt16:
                            toWrite = ushort.Parse(ioArg.Value.ToString()?? string.Empty);
                            break;
                        case EnumDataType.Int16:
                            toWrite = short.Parse(ioArg.Value.ToString()?? string.Empty);
                            break;
                        case EnumDataType.UInt32:
                            toWrite = uint.Parse(ioArg.Value.ToString()?? string.Empty);
                            break;
                        case EnumDataType.Int32:
                            toWrite = int.Parse(ioArg.Value.ToString()?? string.Empty);
                            break;
                        case EnumDataType.Float:
                            toWrite = float.Parse(ioArg.Value.ToString()?? string.Empty);
                            break;
                        case EnumDataType.Ascii:
                            toWrite = GetStringBytes(ioArg);
                            break;
                        default:
                            rpcResponse.Description = $"类型{EnumDataType.Float}不支持写入";
                            break;
                    }

                    if (toWrite == null)
                    {
                        rpcResponse.Description = "解析错误";
                        return rpcResponse;
                    }

                    //通用方法
                    if (method == nameof(Read))
                    {
                        var dataItem = DataItem.FromAddress(ioArg.Address);
                        if (ioArg.ValueType == EnumDataType.Ascii)
                        {
                            //先写入长度
                            await _plc?.WriteAsync(dataItem.DataType, dataItem.DB, dataItem.StartByteAdr + 1,
                                (byte)((byte[])toWrite).Length);
                            //在写入字符串内容
                            await _plc?.WriteAsync(dataItem.DataType, dataItem.DB, dataItem.StartByteAdr + 2,
                                (byte[])toWrite);
                        }
                        else
                            await _plc?.WriteAsync(ioArg.Address, toWrite);

                        rpcResponse.IsSuccess = true;
                        return rpcResponse;
                    }

                    //数组字符串
                    if (method == nameof(ReadByteString))
                    {
                        var arrParams = ioArg.Address.Trim().Split(',');
                        if (arrParams.Length == 2)
                        {
                            var dataItem = DataItem.FromAddress(arrParams[0]);
                            await _plc?.WriteAsync(dataItem.DataType, dataItem.DB, dataItem.StartByteAdr, toWrite);
                            rpcResponse.IsSuccess = true;
                            return rpcResponse;
                        }
                        else
                            rpcResponse.Description = $"地址错误:{method}";
                    }
                    else
                        rpcResponse.Description = $"不支持写入:{method}";
                }
            }
            catch (Exception ex)
            {
                rpcResponse.Description = $"写入失败,[method]:{method},[ioArg]:{ioArg},[ex]:{ex}";
            }

            return rpcResponse;
        }

        public void Dispose()
        {
            try
            {
                Logger.LogDebug("Device:[{@a}] Driver dispose", _device);

                _plc = null;

                // Suppress finalization.
                GC.SuppressFinalize(this);
            }
            catch (Exception ex)
            {
                Logger.LogDebug("Device:[{@a}] Driver dispose failed", _device);
            }
        }
        
        private byte[]? GetStringBytes(DriverAddressIoArgDto ioArg)
        {
            var toWriteString = ioArg.Value.ToString();

            if (string.IsNullOrEmpty(toWriteString))
            {
                return Array.Empty<byte>();
            }
            
            try
            {
                var arrParams = ioArg.Address.Trim().Split(',');
                var length = 0;//最大长度，因为字符串后面得补满'\0'
                //直接读取byte[]的方式
                if (arrParams.Length == 2)
                {
                    //如DB100.DBW23,10
                    TryParse(arrParams[1], out length);
                    if (toWriteString.Length > length)
                        toWriteString = toWriteString.Take(length).ToString();
                    if (toWriteString.Length < length)
                        toWriteString = toWriteString.PadRight(length, '\0');
                }
                //使用西门子String读取
                else
                {
                    //如DB100.DBW23
                    var dataItem = DataItem.FromAddress(ioArg.Address);
                    var head = _plc?.ReadBytes(dataItem.DataType, dataItem.DB, dataItem.StartByteAdr, 2);
                    length = head[0];
                    if (toWriteString.Length > length)
                        toWriteString = toWriteString.Take(length).ToString();
                }
 
                switch (ioArg.ValueType)
                {
                    case EnumDataType.Utf8:
                        return Encoding.UTF8.GetBytes(toWriteString);
                    case EnumDataType.Gb2312:
                        var encoding = Encoding.GetEncoding("gb2312");
                        var fromBytes = Encoding.UTF8.GetBytes(toWriteString);
                        return Encoding.Convert(Encoding.UTF8, encoding, fromBytes);
                    case EnumDataType.Ascii:
                    default:
                        return Encoding.ASCII.GetBytes(toWriteString);
                }
            }
            catch (Exception e)
            {
                throw new Exception("字符串解析异常");
            }
        }
 
        private static string GetString(EnumDataType dataType, byte[] strBytes)
        {
            var str = string.Empty;
            switch (dataType)
            {
                case EnumDataType.Utf8:
                    str = Encoding.UTF8.GetString(strBytes);
                    break;
                case EnumDataType.Gb2312:
                    var fromEncoding = Encoding.GetEncoding("gb2312");
                    var toBytes = Encoding.Convert(fromEncoding, Encoding.UTF8, strBytes);
                    str = Encoding.UTF8.GetString(toBytes);
                    break;
                case EnumDataType.Ascii:
                default:
                    var strRaw = Encoding.ASCII.GetString(strBytes.Where(x => x is >= 0x20 and <= 0x7E).ToArray());
                    break;
            }

            return str.TrimEnd(['\0']);
        }
    }
}
