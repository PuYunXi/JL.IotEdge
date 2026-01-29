using System.IO.Ports;
using System.Net.Sockets;
using System.Text;
using DriverPluginInterface;
using DriverPluginInterface.Attributes;
using DriverPluginInterface.Dtos;
using JL.IotEdge.Enums;
using Microsoft.Extensions.Logging;
using Modbus.Device;
using Modbus.Serial;

namespace JL.Driver.Modbus;

    [DriverSupport("TCP")]
    [DriverSupport("UDP")]
    [DriverSupport("Rtu")]
    [DriverSupport("Rtu Over TCP")]
    [DriverSupport("Rtu Over UDP")]
    [DriverSupport("Ascii")]
    [DriverSupport("Ascii Over TCP")]
    [DriverSupport("Ascii Over UDP")]
    [DriverInfo("ModBusMaster","Modbus协议驱动", "Copyright©2025 JHI.CC All rights reserved.")]
    public class DeviceModBusMaster : IDriver
    {
        private TcpClient? _tcpClient;
        private UdpClient? _udpClient;
        private SerialPort? _serialPort;
        private ModbusMaster? _master;
        private SerialPortAdapter? _adapter;
        public ILogger Logger { get; set; }
        private readonly string _device;

        #region 配置参数

        [ConfigParameter("设备Id","")]
        public string DeviceId { get; set; }

        [ConfigParameter("主站类型","Tcp")] 
        private EnumMasterType MasterType { get; set; } = EnumMasterType.Tcp;

        [ConfigParameter("IP地址","127.0.0.1")] 
        private string IpAddress { get; set; } = "127.0.0.1";

        [ConfigParameter("端口号","502")] 
        private int Port { get; set; } = 502;

        [ConfigParameter("串口名", "COM1")] 
        private string PortName { get; set; } = "COM1";

        [ConfigParameter("波特率","9600")] 
        private int BaudRate { get; set; } = 9600;

        [ConfigParameter("数据位","8")] 
        private int DataBits { get; set; } = 8;

        [ConfigParameter("校验位","None")] 
        private Parity Parity { get; set; } = Parity.None;

        [ConfigParameter("停止位","One")] 
        private StopBits StopBits { get; set; } = StopBits.One;

        [ConfigParameter("从站号","1")] 
        private byte SlaveAddress { get; set; } = 1;

        [ConfigParameter("超时时间ms","3000")] 
        public int Timeout { get; set; } = 3000;

        [ConfigParameter("最小通讯周期ms","3000")]
        public uint MinPeriod { get; set; } = 3000;

        #endregion

        #region 生命周期

        /// <summary>
        /// 反射构造函数
        /// </summary>
        /// <param name="device"></param>
        /// <param name="logger"></param>
        public DeviceModBusMaster(string device, ILogger logger)
        {
            _device = device;
            Logger = logger;
            Logger.LogInformation("Device:[{@a}] Driver Create", _device);
        }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool IsConnected
        {
            get
            {
                switch (MasterType)
                {
                    case EnumMasterType.Tcp:
                    case EnumMasterType.RtuOnTcp:
                    case EnumMasterType.AsciiOnTcp:
                        return _tcpClient != null && _master != null && _tcpClient.Connected;
                    case EnumMasterType.Udp:
                    case EnumMasterType.RtuOnUdp:
                    case EnumMasterType.AsciiOnUdp:
                        return _udpClient != null && _master != null && _udpClient.Client.Connected;
                    case EnumMasterType.Rtu:
                    case EnumMasterType.Ascii:
                        return _serialPort != null && _master != null && _serialPort.IsOpen;
                    default:
                        return false;
                }
            }
        }

        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        public bool Connect()
        {
            try
            {
                Logger.LogDebug("Device:[{@a}] Driver connect", _device);
                switch (MasterType)
                {
                    case EnumMasterType.Tcp:
                        _tcpClient = new TcpClient(IpAddress, Port);
                        _tcpClient.ReceiveTimeout = Timeout;
                        _tcpClient.SendTimeout = Timeout;
                        _master = ModbusIpMaster.CreateIp(_tcpClient);
                        break;
                    case EnumMasterType.Udp:
                        _udpClient = new UdpClient(IpAddress, Port);
                        _udpClient.Client.ReceiveTimeout = Timeout;
                        _udpClient.Client.SendTimeout = Timeout;
                        _master = ModbusIpMaster.CreateIp(_udpClient);
                        break;
                    case EnumMasterType.Rtu:
                        _serialPort = new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);
                        _serialPort.ReadTimeout = Timeout;
                        _serialPort.WriteTimeout = Timeout;
                        _serialPort.Open();
                        _adapter = new SerialPortAdapter(_serialPort);
                        _master = ModbusSerialMaster.CreateRtu(_adapter);
                        break;
                    case EnumMasterType.RtuOnTcp:
                        _tcpClient = new TcpClient(IpAddress, Port);
                        _tcpClient.ReceiveTimeout = Timeout;
                        _tcpClient.SendTimeout = Timeout;
                        _master = ModbusSerialMaster.CreateRtu(_tcpClient);
                        break;
                    case EnumMasterType.RtuOnUdp:
                        _udpClient = new UdpClient(IpAddress, Port);
                        _udpClient.Client.ReceiveTimeout = Timeout;
                        _udpClient.Client.SendTimeout = Timeout;
                        _master = ModbusSerialMaster.CreateRtu(_udpClient);
                        break;
                    case EnumMasterType.Ascii:
                        _serialPort = new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);
                        _serialPort.ReadTimeout = Timeout;
                        _serialPort.WriteTimeout = Timeout;
                        _serialPort.Open();
                        _adapter = new SerialPortAdapter(_serialPort);
                        _master = ModbusSerialMaster.CreateAscii(_adapter);
                        break;
                    case EnumMasterType.AsciiOnTcp:
                        _tcpClient = new TcpClient(IpAddress, Port);
                        _tcpClient.ReceiveTimeout = Timeout;
                        _tcpClient.SendTimeout = Timeout;
                        _master = ModbusSerialMaster.CreateAscii(_tcpClient);
                        break;
                    case EnumMasterType.AsciiOnUdp:
                        _udpClient = new UdpClient(IpAddress, Port);
                        _udpClient.Client.ReceiveTimeout = Timeout;
                        _udpClient.Client.SendTimeout = Timeout;
                        _master = ModbusSerialMaster.CreateAscii(_udpClient);
                        break;
                }

                _master!.Transport.ReadTimeout = Timeout;
                _master!.Transport.WriteTimeout = Timeout;
            }
            catch (Exception ex)
            {
                Logger.LogDebug("Device:[{@a}] Driver connect failed", _device);
                return false;
            }

            return IsConnected;
        }

        /// <summary>
        /// 断开
        /// </summary>
        /// <returns></returns>
        public bool Close()
        {
            try
            {
                _tcpClient?.Close();
                _udpClient?.Close();
                _serialPort?.Close();
                Logger.LogDebug("Device:[{@a}] Driver close", _device);
                return !IsConnected;
            }
            catch (Exception ex)
            {
                Logger.LogDebug("Device:[{@a}] Driver close failed", _device);
                return false;
            }
        }

        /// <summary>
        /// 释放
        /// </summary>
        public void Dispose()
        {
            try
            {
                _tcpClient?.Dispose();
                _udpClient?.Dispose();
                _serialPort?.Dispose();
                _master?.Dispose();

                // Suppress finalization.
                GC.SuppressFinalize(this);

                Logger.LogDebug("Device:[{@a}] Driver dispose", _device);
            }
            catch (Exception ex)
            {
                Logger.LogDebug("Device:[{@a}] Driver dispose failed", _device);
            }
        }

        #endregion

        #region 读写方法

        /// <summary>
        /// 批量读后缓存
        /// </summary>
        private Dictionary<string, object> _cache = new();
        private Dictionary<string, string> _cacheType = new();
        private Dictionary<string, ushort> _cacheStart = new();
        [Method("多地址读取", description: "多地址读取缓存")]
        public DriverReturnValueDto ReadMultiple(DriverAddressIoArgDto ioArg)
        {
            byte slaveId = SlaveAddress;
            if (ioArg.Address.Contains('|'))
            {
                slaveId = byte.Parse(ioArg.Address.Split('|')[0]);
                ioArg.Address = ioArg.Address.Split('|')[1];
            }
            var args = ioArg.Address.Split(',');
            var func = args[0];//功能码
            var startAddress = ushort.Parse(args[1]);//开始地址
            var length = ushort.Parse(args[2]);//读取字数
            var cacheKey = args[3];//缓存字典名
            _cacheStart[cacheKey] = startAddress;
            try
            {

                switch (func)
                {
                    case "1":
                        var coils = _master.ReadCoils(slaveId, startAddress, length);
                        _cache[cacheKey] = coils;
                        _cacheType[cacheKey] = "bool";
                        break;
                    case "2":
                        var inputs = _master.ReadInputs(slaveId, startAddress, length);
                        _cache[cacheKey] = inputs;
                        _cacheType[cacheKey] = "bool";
                        break;
                    case "3":
                        var holdingRs = _master.ReadHoldingRegisters(slaveId, startAddress, length);
                        _cache[cacheKey] = holdingRs;
                        _cacheType[cacheKey] = "ushort";
                        break;
                    case "4":
                        var inputRs = _master.ReadInputRegisters(slaveId, startAddress, length);
                        _cache[cacheKey] = inputRs;
                        _cacheType[cacheKey] = "ushort";
                        break;
                }

                return new DriverReturnValueDto()
                {
                    Status = EnumVariableStatus.Good,
                    Value = _cache[cacheKey]
                };
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Device:[{_device}],ReadMultiple(),Error");
                _cache[cacheKey] = null;
                _cacheStart[cacheKey] = 0;
                return new DriverReturnValueDto()
                {
                    Status = EnumVariableStatus.Bad
                };
            }

        }

        /// <summary>
        /// 从缓存内读
        /// </summary>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        [Method("从缓存读取", description: "从缓存读取")]
        public DriverReturnValueDto ReadFromCache(DriverAddressIoArgDto ioArg)
        {
            DriverReturnValueDto ret = new();
            try
            {
                string cacheName = _cache.Any() ? _cache.FirstOrDefault().Key : "0";
                int startIndex = 0;
                if (ioArg.Address.Contains(","))
                {
                    var args = ioArg.Address.Split(',');
                    cacheName = args[0];
                    startIndex = ushort.Parse(args[1]) - _cacheStart[cacheName];
                }
                else
                {
                    startIndex = ushort.Parse(ioArg.Address) - _cacheStart[cacheName];
                }


                if (_cache.ContainsKey(cacheName) && _cache[cacheName] != null)
                {
                    if (_cacheType[cacheName] == "ushort")
                    {
                        var cacheBuffers = (ushort[])_cache[cacheName];
                        var wordLen = GetModbusReadCount(0, ioArg.ValueType);
                        var rawBuffers = cacheBuffers.Skip(startIndex).Take(wordLen).ToArray();


                        var retBuffers = ChangeBuffersOrder(rawBuffers, ioArg.EndianType);
                        if (ioArg.ValueType == EnumDataType.Ascii)
                            retBuffers = rawBuffers;


                        ret.Status = EnumVariableStatus.Good;
                        if (ioArg.ValueType == EnumDataType.UInt16)
                            ret.Value = retBuffers[0];
                        else if (ioArg.ValueType == EnumDataType.Int16)
                            ret.Value = (short)retBuffers[0];
                        else if (ioArg.ValueType == EnumDataType.Bcd16)
                            ret.Value = ModBusDataConvert.GetBCD(GetBytes(retBuffers));
                        else if (ioArg.ValueType == EnumDataType.UInt32)
                            ret.Value = (uint)(retBuffers[0] << 16) + retBuffers[1];
                        else if (ioArg.ValueType == EnumDataType.Int32)
                            ret.Value = (retBuffers[0] << 16) + retBuffers[1];
                        else if (ioArg.ValueType == EnumDataType.Bcd32)
                        {
                            var newBuffers = new ushort[2] { retBuffers[1], retBuffers[0] };
                            ret.Value = ModBusDataConvert.GetBCD(GetBytes(newBuffers));
                        }
                        else if (ioArg.ValueType == EnumDataType.Float)
                        {
                            var bytes = new[]
                            {
                            (byte)(retBuffers[1] & 0xff), (byte)((retBuffers[1] >> 8) & 0xff),
                            (byte)(retBuffers[0] & 0xff), (byte)((retBuffers[0] >> 8) & 0xff)
                        };
                            ret.Value = BitConverter.ToSingle(bytes, 0);
                        }
                        else if (ioArg.ValueType == EnumDataType.UInt64)
                        {
                            var bytes = new[]
                            {
                            (byte)(retBuffers[0] & 0xff), (byte)((retBuffers[0] >> 8) & 0xff),
                            (byte)(retBuffers[1] & 0xff), (byte)((retBuffers[1] >> 8) & 0xff),
                            (byte)(retBuffers[2] & 0xff), (byte)((retBuffers[2] >> 8) & 0xff),
                            (byte)(retBuffers[3] & 0xff), (byte)((retBuffers[3] >> 8) & 0xff)
                        };
                            ret.Value = BitConverter.ToUInt64(bytes, 0);
                        }
                        else if (ioArg.ValueType == EnumDataType.Int64)
                        {
                            var bytes = new[]
                            {
                            (byte)(retBuffers[0] & 0xff), (byte)((retBuffers[0] >> 8) & 0xff),
                            (byte)(retBuffers[1] & 0xff), (byte)((retBuffers[1] >> 8) & 0xff),
                            (byte)(retBuffers[2] & 0xff), (byte)((retBuffers[2] >> 8) & 0xff),
                            (byte)(retBuffers[3] & 0xff), (byte)((retBuffers[3] >> 8) & 0xff)
                        };
                            ret.Value = BitConverter.ToInt64(bytes, 0);
                        }
                        else if (ioArg.ValueType == EnumDataType.Double)
                        {
                            var bytes = new[]
                            {
                            (byte)(retBuffers[0] & 0xff), (byte)((retBuffers[0] >> 8) & 0xff),
                            (byte)(retBuffers[1] & 0xff), (byte)((retBuffers[1] >> 8) & 0xff),
                            (byte)(retBuffers[2] & 0xff), (byte)((retBuffers[2] >> 8) & 0xff),
                            (byte)(retBuffers[3] & 0xff), (byte)((retBuffers[3] >> 8) & 0xff)
                        };
                            ret.Value = BitConverter.ToDouble(bytes, 0);
                        }
                        else if (ioArg.ValueType == EnumDataType.Ascii)
                        {
                            var str = Encoding.ASCII.GetString(GetBytes(retBuffers).Where(x => x is >= 32 and <= 126).ToArray());
                            if (str.Contains('\0'))
                                str = str.Split('\0')[0];
                            ret.Value = str;
                        }
                        else
                        {
                            ret.Status = EnumVariableStatus.UnKnow;
                            ret.Message = "类型未定义";
                            Logger.LogError($"Device:[{_device}],[{ioArg.ValueType}]类型未定义");
                        }
                    }
                    else if (_cacheType[cacheName] == "bool")
                    {
                        ret.Status = EnumVariableStatus.Good;

                        var cacheBuffers = (bool[])_cache[cacheName];
                        var boolValue = cacheBuffers.Skip(startIndex).ToArray()[0];
                        if (ioArg.ValueType == EnumDataType.Bool)
                            ret.Value = boolValue;
                        else
                        {
                            ret.Value = boolValue ? 1 : 0;
                        }
                    }


                }
                else
                {
                    ret.Status = EnumVariableStatus.Bad;
                }
            }
            catch (Exception ex)
            {
                ret.Status = EnumVariableStatus.Bad;
                Logger.LogError(ex, $"Device:[{_device}],ReadFromCache(),Error");
            }

            return ret;
        }

        /// <summary>
        /// 功能码03
        /// </summary>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        [Method("功能码:03", description: "HoldingRegisters读保持寄存器")]
        public DriverReturnValueDto HoldingRegisters(DriverAddressIoArgDto ioArg)
        {
            DriverReturnValueDto ret = new();
            try
            {
                if (IsConnected)
                    ret = ReadRegistersBuffers(3, ioArg);
                else
                {
                    ret.Status = EnumVariableStatus.Bad;
                    ret.Message = "TCP连接异常";
                }
            }
            catch (Exception ex)
            {
                ret.Status = EnumVariableStatus.UnKnow;
                ret.Message = ex.Message;
                Logger.LogError(ex, $"Device:[{_device}],ReadHoldingRegisters(),Error");
            }

            return ret;
        }

        /// <summary>
        /// 功能码04
        /// </summary>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        [Method("功能码:04", description: "HoldingRegisters读输入寄存器")]
        public DriverReturnValueDto InputRegisters(DriverAddressIoArgDto ioArg)
        {
            DriverReturnValueDto ret = new();
            try
            {
                if (IsConnected)
                    ret = ReadRegistersBuffers(4, ioArg);
                else
                {
                    ret.Status = EnumVariableStatus.Bad;
                    ret.Message = "TCP连接异常";
                }
            }
            catch (Exception ex)
            {
                ret.Status = EnumVariableStatus.UnKnow;
                ret.Message = ex.Message;
                Logger.LogError(ex, $"Device:[{_device}],ReadInputRegisters(),Error");
            }

            return ret;
        }

        /// <summary>
        /// 功能码01
        /// </summary>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        [Method("功能码:01", description: "Coil读线圈")]
        public DriverReturnValueDto Coil(DriverAddressIoArgDto ioArg)
        {
            DriverReturnValueDto ret = new();
            try
            {
                if (IsConnected)
                {
                    var (slaveAddress, ioAddress) = GetSlaveAddress(ioArg);
                    var retBool = _master.ReadCoils(slaveAddress, ushort.Parse(ioAddress), 1)[0];
                    if (ioArg.ValueType == EnumDataType.Bit)
                    {
                        if (retBool)
                            ret.Value = 1;
                        else
                            ret.Value = 0;
                    }
                    else
                        ret.Value = retBool;

                    ret.Status = EnumVariableStatus.Good;
                }
                else
                {
                    ret.Status = EnumVariableStatus.Bad;
                    ret.Message = "TCP连接异常";
                }
            }
            catch (Exception ex)
            {
                ret.Status = EnumVariableStatus.UnKnow;
                ret.Message = ex.Message;
                Logger.LogError(ex, $"Device:[{_device}],ReadCoil(),Error");
            }

            return ret;
        }

        /// <summary>
        /// 功能码02
        /// </summary>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        [Method("功能码:02", description: "Input读输入")]
        public DriverReturnValueDto Input(DriverAddressIoArgDto ioArg)
        {
            DriverReturnValueDto ret = new();
            try
            {
                if (IsConnected)
                {
                    var (slaveAddress, ioAddress) = GetSlaveAddress(ioArg);
                    var retBool = _master.ReadInputs(slaveAddress, ushort.Parse(ioAddress), 1)[0];
                    if (ioArg.ValueType == EnumDataType.Bit)
                    {
                        if (retBool)
                            ret.Value = 1;
                        else
                            ret.Value = 0;
                    }
                    else
                        ret.Value = retBool;

                    ret.Status = EnumVariableStatus.Good;
                }
                else
                {
                    ret.Status = EnumVariableStatus.Bad;
                    ret.Message = "TCP连接异常";
                }
            }
            catch (Exception ex)
            {
                ret.Status = EnumVariableStatus.UnKnow;
                ret.Message = ex.Message;
                Logger.LogError(ex, $"Device:[{_device}],ReadInput(),Error");
            }

            return ret;
        }


        [Method("Read方法样例", description: "Read方法样例描述")]
        public DriverReturnValueDto Read(DriverAddressIoArgDto ioArg)
        {
            DriverReturnValueDto ret = new DriverReturnValueDto
            {
                Message = "",
                Status = EnumVariableStatus.Good,
                Value = $"{DeviceId} {DateTime.Now.ToString("O")} Read {ioArg.Address}"
            };
            return ret;
        }


/*
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="requestId"></param>
        /// <param name="method"></param>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        public async Task<RpcResponse> WriteAsync(string requestId, string method, DriverAddressIoArgDto ioArg)
        {
            RpcResponse rpcResponse = new() { IsSuccess = false };
            try
            {
                if (!IsConnected)
                    rpcResponse.Description = "设备连接已断开";
                else
                {
                    ushort address, count;
                    AnalyzeAddress(ioArg, out address, out count);
                    var (slaveAddress, ioAddress) = GetSlaveAddress(ioArg);

                    //功能码01
                    if (method == nameof(Coil))
                    {
                        var value = ioArg.Value.ToString() == "1" || ioArg.Value.ToString().ToLower() == "true";
                        await _master.WriteSingleCoilAsync(slaveAddress, address, value);
                        rpcResponse.IsSuccess = true;
                        return rpcResponse;
                    }

                    //功能码03
                    if (method == nameof(HoldingRegisters))
                    {
                        ushort[] shortArray = new ushort[count];
                        ushort[] toWriteArray = null;
                        switch (ioArg.ValueType)
                        {
                            case EnumDataType.AsciiStr:
                                ModBusDataConvert.SetString(shortArray, 0, ioArg.Value.ToString());
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, shortArray);
                                break;
                            case EnumDataType.Float:
                                var f = float.Parse(ioArg.Value.ToString());
                                var fValue = BitConverter.SingleToUInt32Bits(f);
                                shortArray[1] = (ushort)(fValue & 0xffff);
                                shortArray[0] = (ushort)(fValue >> 16 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.Int16:
                                shortArray[0] = (ushort)short.Parse(ioArg.Value.ToString());
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.Uint16:
                                shortArray[0] = ushort.Parse(ioArg.Value.ToString());
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.Int32:
                                var int32Value = int.Parse(ioArg.Value.ToString());
                                shortArray[1] = (ushort)(int32Value & 0xffff);
                                shortArray[0] = (ushort)(int32Value >> 16 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.Uint32:
                                var uInt32Value = uint.Parse(ioArg.Value.ToString());
                                shortArray[1] = (ushort)(uInt32Value & 0xffff);
                                shortArray[0] = (ushort)(uInt32Value >> 16 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.Int64:
                                var int64Value = long.Parse(ioArg.Value.ToString());
                                shortArray[3] = (ushort)(int64Value & 0xffff);
                                shortArray[2] = (ushort)(int64Value >> 16 & 0xffff);
                                shortArray[1] = (ushort)(int64Value >> 32 & 0xffff);
                                shortArray[0] = (ushort)(int64Value >> 48 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, shortArray);
                                break;
                            case EnumDataType.Uint64:
                                var uInt64Value = ulong.Parse(ioArg.Value.ToString());
                                shortArray[3] = (ushort)(uInt64Value & 0xffff);
                                shortArray[2] = (ushort)(uInt64Value >> 16 & 0xffff);
                                shortArray[1] = (ushort)(uInt64Value >> 32 & 0xffff);
                                shortArray[0] = (ushort)(uInt64Value >> 48 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, shortArray);
                                break;
                            case EnumDataType.Double:
                                double d = double.Parse(ioArg.Value.ToString());
                                var ulongValue = BitConverter.DoubleToUInt64Bits(d);
                                shortArray[3] = (ushort)(ulongValue & 0xffff);
                                shortArray[2] = (ushort)(ulongValue >> 16 & 0xffff);
                                shortArray[1] = (ushort)(ulongValue >> 32 & 0xffff);
                                shortArray[0] = (ushort)(ulongValue >> 48 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray.ToArray());
                                break;
                            default:
                                throw new ArgumentException("数据类型未实现写入");
                        }

                        rpcResponse.IsSuccess = true;
                        return rpcResponse;
                    }

                    rpcResponse.Description = $"不支持写入:{method}";
                }
            }
            catch (Exception ex)
            {
                rpcResponse.Description = $"写入失败,[method]:{method},[ioArg]:{ioArg},[ex]:{ex}";
                _logger.LogError(ex, $"Device:[{_device}],WriteAsync(),Error");
            }

            return rpcResponse;
        }
*/
        #endregion

        #region 私有方法

        /// <summary>
        /// 读功能码03、或04
        /// </summary>
        /// <param name="funCode"></param>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        private DriverReturnValueDto ReadRegistersBuffers(byte funCode, DriverAddressIoArgDto ioArg)
        {
            DriverReturnValueDto ret = new() { Status = EnumVariableStatus.Good };
            if (!IsConnected)
                ret.Status = EnumVariableStatus.Bad;
            else
            {
                ushort startAddress, count;
                ret = AnalyzeAddress(ioArg, out startAddress, out count);
                var (slaveAddress, ioAddress) = GetSlaveAddress(ioArg);

                if (ret.Status != EnumVariableStatus.Good)
                    return ret;
                try
                {
                    var rawBuffers = new ushort[] { };
                    if (funCode == 3)
                        rawBuffers = _master.ReadHoldingRegisters(slaveAddress, startAddress, count);
                    else if (funCode == 4)
                        rawBuffers = _master.ReadInputRegisters(slaveAddress, startAddress, count);

                    var retBuffers = ChangeBuffersOrder(rawBuffers, ioArg.EndianType);
                    if (ioArg.ValueType == EnumDataType.Ascii)
                        retBuffers = rawBuffers;

                    if (ioArg.ValueType == EnumDataType.UInt16)
                        ret.Value = retBuffers[0];
                    else if (ioArg.ValueType == EnumDataType.Int16)
                        ret.Value = (short)retBuffers[0];
                    else if (ioArg.ValueType == EnumDataType.Bcd16)
                        ret.Value = ModBusDataConvert.GetBCD(GetBytes(retBuffers));
                    else if (ioArg.ValueType == EnumDataType.UInt32)
                        ret.Value = (uint)(retBuffers[0] << 16) + retBuffers[1];
                    else if (ioArg.ValueType == EnumDataType.Int32)
                        ret.Value = (retBuffers[0] << 16) + retBuffers[1];
                    else if (ioArg.ValueType == EnumDataType.Bcd32)
                    {
                        var newBuffers = new ushort[2] { retBuffers[1], retBuffers[0] };
                        ret.Value = ModBusDataConvert.GetBCD(GetBytes(newBuffers));
                    }
                    else if (ioArg.ValueType == EnumDataType.Float)
                    {
                        var bytes = new[]
                        {
                            (byte)(retBuffers[1] & 0xff), (byte)((retBuffers[1] >> 8) & 0xff),
                            (byte)(retBuffers[0] & 0xff), (byte)((retBuffers[0] >> 8) & 0xff)
                        };
                        ret.Value = BitConverter.ToSingle(bytes, 0);
                    }
                    else if (ioArg.ValueType == EnumDataType.UInt64)
                    {
                        var bytes = new[]
                        {
                            (byte)(retBuffers[3] & 0xff), (byte)((retBuffers[3] >> 8) & 0xff),
                            (byte)(retBuffers[2] & 0xff), (byte)((retBuffers[2] >> 8) & 0xff),
                            (byte)(retBuffers[1] & 0xff), (byte)((retBuffers[1] >> 8) & 0xff),
                            (byte)(retBuffers[0] & 0xff), (byte)((retBuffers[0] >> 8) & 0xff)
                        };
                        ret.Value = BitConverter.ToUInt64(bytes, 0);
                    }
                    else if (ioArg.ValueType == EnumDataType.Int64)
                    {
                        var bytes = new[]
                        {
                            (byte)(retBuffers[3] & 0xff), (byte)((retBuffers[3] >> 8) & 0xff),
                            (byte)(retBuffers[2] & 0xff), (byte)((retBuffers[2] >> 8) & 0xff),
                            (byte)(retBuffers[1] & 0xff), (byte)((retBuffers[1] >> 8) & 0xff),
                            (byte)(retBuffers[0] & 0xff), (byte)((retBuffers[0] >> 8) & 0xff)
                        };
                        ret.Value = BitConverter.ToInt64(bytes, 0);
                    }
                    else if (ioArg.ValueType == EnumDataType.Double)
                    {
                        var bytes = new[]
                        {
                            (byte)(retBuffers[3] & 0xff), (byte)((retBuffers[3] >> 8) & 0xff),
                            (byte)(retBuffers[2] & 0xff), (byte)((retBuffers[2] >> 8) & 0xff),
                            (byte)(retBuffers[1] & 0xff), (byte)((retBuffers[1] >> 8) & 0xff),
                            (byte)(retBuffers[0] & 0xff), (byte)((retBuffers[0] >> 8) & 0xff)
                        };
                        ret.Value = BitConverter.ToDouble(bytes, 0);
                    }
                    else if (ioArg.ValueType == EnumDataType.Ascii)
                    {
                        var str = Encoding.ASCII.GetString(GetBytes(retBuffers).Where(x => x is >= 32 and <= 126).ToArray());
                        if (str.Contains('\0'))
                            str = str.Split('\0')[0];
                        ret.Value = str;
                    }
                    else
                    {
                        ret.Status = EnumVariableStatus.UnKnow;
                        ret.Message = "类型未定义";
                        Logger.LogError($"Device:[{_device}],[{ioArg.ValueType}]类型未定义");
                    }
                }
                catch (Exception ex)
                {
                    ret.Status = EnumVariableStatus.Bad;
                    ret.Message = ex.Message;
                    Logger.LogError(ex, $"Device:[{_device}],ReadRegistersBuffers(),Error");
                }
            }


            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="functionCode"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        private ushort GetModbusReadCount(uint functionCode, EnumDataType dataType)
        {
            if (dataType.ToString().Contains("32") || dataType.ToString().Contains("Float"))
                return 2;
            if (dataType.ToString().Contains("64") || dataType.ToString().Contains("Double"))
                return 4;
            return 1;
        }

        /// <summary>
        /// 大小端转换
        /// </summary>
        /// <param name="buffers"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        private ushort[] ChangeBuffersOrder(ushort[] buffers, EnumEndian dataType)
        {
            int datalen = buffers.Length;
            ushort[] newBuffers = new ushort[datalen];
            if (dataType == EnumEndian.None)
            {
                newBuffers = buffers;
            }
            else
            {

                if (datalen == 1)//16位
                {
                    switch (dataType)
                    {
                        case EnumEndian.LittleEndian://BA
                            var ab = BitConverter.GetBytes(buffers[0]);
                            newBuffers[0] = BitConverter.ToUInt16(new byte[] { ab[1], ab[0] });
                            break;
                        case EnumEndian.BigEndian://AB
                        default:
                            newBuffers[0] = buffers[0];
                            break;
                    }
                }
                else if (datalen == 2)//32位 
                {
                    newBuffers = new ushort[2];
                    var ab = BitConverter.GetBytes(buffers[0]);
                    var cd = BitConverter.GetBytes(buffers[1]);
                    var _ab = new byte[2];
                    var _cd = new byte[2];
                    switch (dataType)
                    {
                        case EnumEndian.BigEndian://ABCD
                            _ab = ab;
                            _cd = cd;
                            break;
                        case EnumEndian.LittleEndian://DCBA
                            _ab[0] = cd[1];
                            _ab[1] = cd[0];
                            _cd[0] = ab[1];
                            _cd[1] = ab[0];
                            break;
                        case EnumEndian.BigEndianSwap://BADC
                            _ab[0] = ab[1];
                            _ab[1] = ab[0];
                            _cd[0] = cd[1];
                            _cd[1] = cd[0];
                            break;
                        case EnumEndian.LittleEndianSwap://CDAB
                            _ab[0] = cd[0];
                            _ab[1] = cd[1];
                            _cd[0] = ab[0];
                            _cd[1] = ab[1];
                            break;
                        default:
                            break;
                    }
                    newBuffers[0] = BitConverter.ToUInt16(_ab, 0);
                    newBuffers[1] = BitConverter.ToUInt16(_cd, 0);
                }
                else if (datalen == 4)//64位
                {
                    newBuffers = new ushort[2];
                    var ab = BitConverter.GetBytes(buffers[0]);
                    var cd = BitConverter.GetBytes(buffers[1]);
                    var ef = BitConverter.GetBytes(buffers[2]);
                    var gh = BitConverter.GetBytes(buffers[3]);
                    var _ab = new byte[2];
                    var _cd = new byte[2];
                    var _ef = new byte[2];
                    var _gh = new byte[2];
                    switch (dataType)
                    {
                        case EnumEndian.BigEndian://AB CD EF GH
                            _ab = ab;
                            _cd = cd;
                            _ef = ef;
                            _gh = gh;
                            break;
                        case EnumEndian.LittleEndian://HG FE DC BA
                            _ab[0] = gh[1];
                            _ab[1] = gh[0];
                            _cd[0] = ef[1];
                            _cd[1] = ef[0];

                            _ef[0] = cd[1];
                            _ef[1] = cd[0];
                            _gh[0] = ab[1];
                            _gh[1] = ab[0];
                            break;
                        case EnumEndian.BigEndianSwap://BA DC FE HG
                            _ab[0] = ab[1];
                            _ab[1] = ab[0];
                            _cd[0] = cd[1];
                            _cd[1] = cd[0];

                            _ef[0] = ef[1];
                            _ef[1] = ef[0];
                            _gh[0] = gh[1];
                            _gh[1] = gh[0];
                            break;
                        case EnumEndian.LittleEndianSwap://GH EF CD AB
                            _ab[0] = gh[0];
                            _ab[1] = gh[1];
                            _cd[0] = ef[0];
                            _cd[1] = ef[1];

                            _ef[0] = cd[0];
                            _ef[1] = cd[1];
                            _gh[0] = ab[0];
                            _gh[1] = ab[1];
                            break;
                        default:
                            break;
                    }
                    newBuffers[0] = BitConverter.ToUInt16(_ab, 0);
                    newBuffers[1] = BitConverter.ToUInt16(_cd, 0);
                    newBuffers[2] = BitConverter.ToUInt16(_ef, 0);
                    newBuffers[3] = BitConverter.ToUInt16(_gh, 0);
                }
                else
                {
                    newBuffers = buffers;
                }
            }
            return newBuffers;
        }

        /// <summary>
        /// ushort数组转byte数组
        /// </summary>
        /// <param name="retBuffers"></param>
        /// <returns></returns>
        private List<byte> GetBytes(ushort[] retBuffers)
        {
            List<byte> vs = new();
            foreach (var retBuffer in retBuffers)
            {
                vs.Add((byte)(retBuffer & 0xFF));
                vs.Add((byte)((retBuffer & 0xFF00) >> 8));
            }

            return vs;
        }

        /// <summary>
        /// 解析出特定站号
        /// </summary>
        /// <param name="ioArg"></param>
        /// <param name="startAddress"></param>
        /// <param name="readCount"></param>
        /// <returns></returns>
        private DriverReturnValueDto AnalyzeAddress(DriverAddressIoArgDto ioArg, out ushort startAddress,
            out ushort readCount)
        {
            var (slaveAddress, ioAddress) = GetSlaveAddress(ioArg);
            DriverReturnValueDto ret = new() { Status = EnumVariableStatus.Good };
            try
            {
                if (ioArg.ValueType == EnumDataType.Ascii)
                {
                    startAddress = ushort.Parse(ioAddress.Split(',')[0]);
                    readCount = ushort.Parse(ioAddress.Split(',')[1]);
                }
                else
                {
                    startAddress = ushort.Parse(ioAddress);
                    readCount = GetModbusReadCount(3, ioArg.ValueType);
                }

                return ret;
            }
            catch (Exception ex)
            {
                ret.Status = EnumVariableStatus.AddressError;
                ret.Message = ex.Message;
                startAddress = 0;
                readCount = 0;
                Logger.LogError(ex, $"Device:[{_device}],AnalyzeAddress(),Error");
                return ret;
            }
        }

        /// <summary>
        /// 支持灵活读取不同SlaveId的数据
        /// </summary>
        /// <param name="ioArg"></param>
        /// <returns></returns>
        private (byte slaveAddress, string ioAddress) GetSlaveAddress(DriverAddressIoArgDto ioArg)
        {
            byte slaveAddress = SlaveAddress;
            string ioAddress = ioArg.Address;
            try
            {
                if (ioArg.Address.Contains('|'))
                {
                    slaveAddress = byte.Parse(ioArg.Address.Split('|')[0]);
                    ioAddress = ioArg.Address.Split('|')[1];
                }

            }
            catch (Exception e)
            {
                Logger.LogError(e, $"Device:[{_device}],AnalyseAddress(),Error");
            }

            return (slaveAddress, ioAddress);
        }
        #endregion
        
        public async Task<RpcOutputDto> WriteAsync(string requestId, string method, DriverAddressIoArgDto ioArg)
        {
            RpcOutputDto rpcResponse = new() { IsSuccess = false };
            try
            {
                if (!IsConnected)
                    rpcResponse.Description = "设备连接已断开";
                else
                {
                    ushort address, count;
                    AnalyzeAddress(ioArg, out address, out count);
                    var (slaveAddress, ioAddress) = GetSlaveAddress(ioArg);

                    //功能码01
                    if (method == nameof(Coil))
                    {
                        var value = ioArg.Value.ToString() == "1" || ioArg.Value.ToString().ToLower() == "true";
                        await _master.WriteSingleCoilAsync(slaveAddress, address, value);
                        rpcResponse.IsSuccess = true;
                        return rpcResponse;
                    }

                    //功能码03
                    if (method == nameof(HoldingRegisters))
                    {
                        ushort[] shortArray = new ushort[count];
                        ushort[] toWriteArray = null;
                        switch (ioArg.ValueType)
                        {
                            case EnumDataType.Ascii:
                                ModBusDataConvert.SetString(shortArray, 0, ioArg.Value.ToString());
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, shortArray);
                                break;
                            case EnumDataType.Float:
                                var f = float.Parse(ioArg.Value.ToString());
                                var fValue = BitConverter.SingleToUInt32Bits(f);
                                shortArray[1] = (ushort)(fValue & 0xffff);
                                shortArray[0] = (ushort)(fValue >> 16 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.Int16:
                                shortArray[0] = (ushort)short.Parse(ioArg.Value.ToString());
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.UInt16:
                                shortArray[0] = ushort.Parse(ioArg.Value.ToString());
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.Int32:
                                var int32Value = int.Parse(ioArg.Value.ToString());
                                shortArray[1] = (ushort)(int32Value & 0xffff);
                                shortArray[0] = (ushort)(int32Value >> 16 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.UInt32:
                                var uInt32Value = uint.Parse(ioArg.Value.ToString());
                                shortArray[1] = (ushort)(uInt32Value & 0xffff);
                                shortArray[0] = (ushort)(uInt32Value >> 16 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray);
                                break;
                            case EnumDataType.Int64:
                                var int64Value = long.Parse(ioArg.Value.ToString());
                                shortArray[3] = (ushort)(int64Value & 0xffff);
                                shortArray[2] = (ushort)(int64Value >> 16 & 0xffff);
                                shortArray[1] = (ushort)(int64Value >> 32 & 0xffff);
                                shortArray[0] = (ushort)(int64Value >> 48 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, shortArray);
                                break;
                            case EnumDataType.UInt64:
                                var uInt64Value = ulong.Parse(ioArg.Value.ToString());
                                shortArray[3] = (ushort)(uInt64Value & 0xffff);
                                shortArray[2] = (ushort)(uInt64Value >> 16 & 0xffff);
                                shortArray[1] = (ushort)(uInt64Value >> 32 & 0xffff);
                                shortArray[0] = (ushort)(uInt64Value >> 48 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, shortArray);
                                break;
                            case EnumDataType.Double:
                                double d = double.Parse(ioArg.Value.ToString());
                                var ulongValue = BitConverter.DoubleToUInt64Bits(d);
                                shortArray[3] = (ushort)(ulongValue & 0xffff);
                                shortArray[2] = (ushort)(ulongValue >> 16 & 0xffff);
                                shortArray[1] = (ushort)(ulongValue >> 32 & 0xffff);
                                shortArray[0] = (ushort)(ulongValue >> 48 & 0xffff);
                                toWriteArray = ChangeBuffersOrder(shortArray, ioArg.EndianType);
                                await _master.WriteMultipleRegistersAsync(slaveAddress, address, toWriteArray.ToArray());
                                break;
                            default:
                                throw new ArgumentException("数据类型未实现写入");
                        }

                        rpcResponse.IsSuccess = true;
                        return rpcResponse;
                    }

                    rpcResponse.Description = $"不支持写入:{method}";
                }
            }
            catch (Exception ex)
            {
                rpcResponse.Description = $"写入失败,[method]:{method},[ioArg]:{ioArg},[ex]:{ex}";
                Logger.LogError(ex, $"Device:[{_device}],WriteAsync(),Error");
            }

            return rpcResponse;
        }

    }