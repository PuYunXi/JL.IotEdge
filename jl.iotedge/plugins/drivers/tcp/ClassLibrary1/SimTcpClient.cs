using DriverPluginInterface;
using DriverPluginInterface.Attributes;
using DriverPluginInterface.Dtos;
using JL.IotEdge.Enums;
using Microsoft.Extensions.Logging;
using SimpleTCP;

namespace JL.Driver.SimTcpClient
{
    [DriverSupport("SimTcpServerDevice")]
    [DriverInfo("SimTcpClient","模拟Tcp协议驱动",  "Copyright JL.IoTEdge@2024-07")]
    public class SimTcpClient : IDriver
    {
        /// <summary>
        /// tcp客户端
        /// </summary>
        private SimpleTcpClient? _client;

        /// <summary>
        /// 缓存最新的服务器返回的原始数据
        /// </summary>
        private byte[]? _latestRcvData;
        public ILogger Logger { get; set; }
        
        private readonly string _device;

        #region 配置参数
        
        [ConfigParameter("设备Id","")] 
        public string DeviceId { get; set; }

        [ConfigParameter(description: "IP地址", defaultValue: "127.0.0.1")] 
        public string IpAddress { get; set; } = "127.0.0.1";

        [ConfigParameter(description:"端口号", defaultValue:"6666")]
        public int Port { get; set; } = 6666;

        /// <summary>
        /// 为了演示枚举类型在web端的录入，这里没用到 但是你可以拿到
        /// </summary>
        [ConfigParameter(description:"连接类型", defaultValue:"Long")]
        public ConnectionType ConnectionType { get; set; } = ConnectionType.Long;

        [ConfigParameter(description:"超时时间ms", defaultValue:"300")] 
        public int Timeout { get; set; } = 300;

        [ConfigParameter(description:"最小通讯周期ms", defaultValue:"3000")] 
        public uint MinPeriod { get; set; } = 3000;
        
        [ConfigParameter("浦杰","3000")] 
        public uint Pujie { get; set; } = 3000;
        
        public bool Yes { get; set; } = true;

        #endregion

        public SimTcpClient(string device, ILogger logger)
        {
            _device = device;
            Logger = logger;

            Logger.LogInformation($"Device:[{_device}],Create()");
        }

        /// <summary>
        /// 判断连接状态
        /// </summary>
        public bool IsConnected
        {
            get
            {
                //客户端对象不为空并且客户端已连接则返回true
                return _client != null && _client.TcpClient.Connected;
            }
        }

        /// <summary>
        /// 进行连接
        /// </summary>
        /// <returns>连接是否成功</returns>
        public bool Connect()
        {
            try
            {
                //进行连接
                _client = new SimpleTcpClient().Connect(IpAddress, Port);
                _client.DataReceived += Client_DataReceived;
            }
            catch (Exception)
            {
                return false;
            }

            return IsConnected;
        }

        /// <summary>
        /// 收到服务端数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Client_DataReceived(object? sender, Message e)
        {
            //如果收到的数据校验正确，则放在内存中
            if (e.Data.Length == 8 && e.Data[0] == 0x08)
                _latestRcvData = e.Data;
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        /// <returns>断开是否成功</returns>
        public bool Close()
        {
            try
            {
                if (_client != null)
                {
                    _client.DataReceived -= Client_DataReceived;
                    //断开连接
                    _client?.Disconnect();
                }

                return !IsConnected;
            }
            catch (Exception)
            {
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
                //释放资源
                _client?.Dispose();
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        private readonly byte[] _sendCmd = { 0x01, 0x02, 0x03, 0x04 };

        /// <summary>
        /// 解析并返回
        /// </summary>
        /// <param name="ioarg">ioarg.Address为起始变量字节编号;ioarg.ValueType为类型</param>
        /// <returns></returns>
        [Method("读模拟设备数据", description: "读模拟设备数据,开始字节和长度")]
        public DriverReturnValueDto Read(DriverAddressIoArgDto ioarg)
        {
            var ret = new DriverReturnValueDto { Status = EnumVariableStatus.Good };
            ushort startIndex;
            //判断地址是否为整数
            if (!ushort.TryParse(ioarg.Address, out startIndex))
            {
                ret.Status = EnumVariableStatus.Bad;
                ret.Message = "起始字节编号错误";
                return ret;
            }

            //连接正常则进行读取
            if (IsConnected)
            {
                try
                {
                    //发送请求
                    _client?.Write(_sendCmd);
                    //等待恢复，这里可以优化
                    Thread.Sleep(Timeout);
                    if (_latestRcvData == null)
                    {
                        ret.Status = EnumVariableStatus.Bad;
                        ret.Message = "没有收到数据";
                    }
                    else
                    {
                        //解析数据，并返回
                        switch (ioarg.ValueType)
                        {
                            case EnumDataType.UByte:
                            case EnumDataType.Byte:
                                ret.Value = _latestRcvData[startIndex];
                                break;
                            case EnumDataType.Int16:
                                var buffer16 = _latestRcvData.Skip(startIndex).Take(2).ToArray();
                                ret.Value = BitConverter.ToInt16(new[] { buffer16[0], buffer16[1] }, 0);
                                break;
                            case EnumDataType.Float:
                                //拿到有用的数据
                                var buffer32 = _latestRcvData.Skip(startIndex).Take(4).ToArray();
                                //大小端转换一下
                                ret.Value = BitConverter.ToSingle(
                                    new[] { buffer32[3], buffer32[2], buffer32[1], buffer32[0] }, 0);
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ret.Status = EnumVariableStatus.Bad;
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

        [Method("方法名称", description: "方法描述")]
        public DriverReturnValueDto ReadHHHH(DriverAddressIoArgDto ioarg)
        {
            var ret = new DriverReturnValueDto { Status = EnumVariableStatus.Good };
            return ret;
        }
        
        public async Task<RpcOutputDto> WriteAsync(string requestId, string method, DriverAddressIoArgDto ioarg)
        {
            RpcOutputDto res = new() { IsSuccess = false, Description = "设备驱动内未实现写入功能" };
            return res;
        }


    }

    public enum ConnectionType
    {
        Long,
        Short
    }
}