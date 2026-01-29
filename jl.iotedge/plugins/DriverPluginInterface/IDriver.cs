using DriverPluginInterface.Dtos;
using Microsoft.Extensions.Logging;

namespace DriverPluginInterface;

public interface IDriver : IDisposable
{
    public string DeviceId { get; }

    public bool IsConnected { get; }

    public int Timeout { get; }

    public uint MinPeriod { get; }

    public ILogger Logger { get; set; }

    public bool Connect();

    public bool Close();

    public DriverReturnValueDto Read(DriverAddressIoArgDto ioArg);

    public Task<RpcOutputDto> WriteAsync(string requestId, string method, DriverAddressIoArgDto ioArg);

}