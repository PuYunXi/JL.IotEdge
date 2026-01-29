using Microsoft.Extensions.Logging;
using PluginInterface;
using PluginInterface.Dtos;

namespace JL.Driver.MelsecMc;

public class DeviceMelsecMc:IDriver
{
    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public string DeviceId { get; }
    public bool IsConnected { get; }
    public int Timeout { get; }
    public uint MinPeriod { get; }
    public ILogger Logger { get; set; }
    public bool Connect()
    {
        throw new NotImplementedException();
    }

    public bool Close()
    {
        throw new NotImplementedException();
    }

    public DriverReturnValueDto Read(DriverAddressIoArgDto ioArg)
    {
        throw new NotImplementedException();
    }

    public Task<RpcOutputDto> WriteAsync(string requestId, string method, DriverAddressIoArgDto ioArg)
    {
        throw new NotImplementedException();
    }
}