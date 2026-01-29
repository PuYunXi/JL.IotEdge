using System.Text.Json;
using DriverPluginInterface.Dtos;
using JL.IotEdge.Enums;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Formatter;
using MQTTnet.Protocol;

namespace JL.IotEdge.Devices;

public class SelfMqttClient
{
    private readonly ILogger<SelfMqttClient> _logger;
    private ManagedMqttClientOptions _options;
    private IManagedMqttClient? Client { get; set; }
    public bool IsConnected => (Client.IsConnected);
    private IConfiguration _configuration;
    public event EventHandler<RpcInputDto> OnExcRpc;

    public SelfMqttClient(
        ILogger<SelfMqttClient> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        StartClientAsync().Wait();
    }

    public async Task StartClientAsync()
    {
        try
        {
            if (Client != null)
            {
                Client.Dispose();
            }

            Client = new MqttFactory().CreateManagedMqttClient();

            #region ClientOptions

            var clientId = _configuration.GetValue<string>("MqttClient:ClientId");
            var userName = _configuration.GetValue<string>("MqttClient:UserName");
            var password = _configuration.GetValue<string>("MqttClient:Password");
            var ipAddress = _configuration.GetValue<string>("MqttClient:IpAddress");
            var port = _configuration.GetValue<int>("MqttClient:Port");

            _options = new ManagedMqttClientOptionsBuilder()
                .WithAutoReconnectDelay(TimeSpan.FromSeconds(5))
                .WithMaxPendingMessages(100000)
                .WithClientOptions(new MqttClientOptionsBuilder()
                    .WithClientId(clientId)
                    .WithTcpServer(ipAddress, port)
                    .WithCredentials(userName, password)
                    .WithTimeout(TimeSpan.FromSeconds(30))
                    .WithKeepAlivePeriod(TimeSpan.FromSeconds(60))
                    .WithProtocolVersion(MqttProtocolVersion.V311)
                    .WithCleanSession(true)
                    .Build())
                .Build();

            #endregion

            Client.ConnectedAsync += Client_ConnectedAsync;
            Client.DisconnectedAsync += Client_DisconnectedAsync;
            Client.ApplicationMessageReceivedAsync += Client_ApplicationMessageReceivedAsync;

            await Client.StartAsync(_options);

            _logger.LogInformation("MQTT WAITING FOR APPLICATION MESSAGES");

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"StartManagedClientAsync FAILED ");
        }
    }

    private async Task Client_ConnectedAsync(MqttClientConnectedEventArgs arg)
    {
        _logger.LogInformation($"MQTT CONNECTED WITH SERVER ");

        var platform = _configuration.GetValue<EnumIotPlatformType>("MqttClient:IoTPlatformType");

        #region Topics

        try
        {
            switch (platform)
            {

                case EnumIotPlatformType.IotCloud:
                case EnumIotPlatformType.IotSharp:
                case EnumIotPlatformType.IotEdge:
                    await Client.SubscribeAsync("devices/+/rpc/request/+/+", MqttQualityOfServiceLevel.ExactlyOnce);
                    await Client.SubscribeAsync("devices/+/attributes/update", MqttQualityOfServiceLevel.ExactlyOnce);
                    await Client.SubscribeAsync("devices/+/attributes/response/+",
                        MqttQualityOfServiceLevel.ExactlyOnce);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MQTT Subscribe FAILED");
        }

        #endregion
    }

    private async Task Client_DisconnectedAsync(MqttClientDisconnectedEventArgs arg)
    {
        try
        {
            _logger.LogError($"MQTT DISCONNECTED WITH SERVER ");
            //await Client.ConnectAsync(_options);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MQTT CONNECTING FAILED");
        }
    }

    private Task Client_ApplicationMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
    {
        _logger.LogDebug(
            $"ApplicationMessageReceived Topic {e.ApplicationMessage.Topic}  QualityOfServiceLevel:{e.ApplicationMessage.QualityOfServiceLevel} Retain:{e.ApplicationMessage.Retain} ");
        try
        {
            if (e.ApplicationMessage.Topic.StartsWith($"devices/") &&
                e.ApplicationMessage.Topic.Contains("/rpc/request/"))
            {
                ReceiveRpc(e);
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                $"ClientId:{e.ClientId} Topic:{e.ApplicationMessage.Topic},Payload:{e.ApplicationMessage.ConvertPayloadToString()}");
        }

        return Task.CompletedTask;
    }

    private void ReceiveRpc(MqttApplicationMessageReceivedEventArgs e)
    {
        try
        {
            var tps = e.ApplicationMessage.Topic.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            var rpcMethodName = tps[4];
            var rpcDeviceName = tps[1];
            var rpcRequestId = tps[5];
            _logger.LogInformation($"rpcMethodName={rpcMethodName} ");
            _logger.LogInformation($"rpcDeviceName={rpcDeviceName} ");
            _logger.LogInformation($"rpcRequestId={rpcRequestId}   ");
            if (!string.IsNullOrEmpty(rpcMethodName) && !string.IsNullOrEmpty(rpcDeviceName) &&
                !string.IsNullOrEmpty(rpcRequestId))
            {
                Task.Run(() =>
                {
                    OnExcRpc?.Invoke(Client, new RpcInputDto()
                    {
                        Method = rpcMethodName,
                        DeviceName = rpcDeviceName,
                        RequestId = rpcRequestId,
                        Params = JsonSerializer.Deserialize<Dictionary<string, object>>(
                            e.ApplicationMessage.ConvertPayloadToString())
                    });
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ReceiveRpc:Topic:{@a},Payload:{@b}",
                e.ApplicationMessage.Topic,
                e.ApplicationMessage.ConvertPayloadToString());
        }
    }
    
}