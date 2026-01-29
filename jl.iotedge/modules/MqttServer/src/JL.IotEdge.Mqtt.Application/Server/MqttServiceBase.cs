using JL.IotEdge.Mqtt.Application.Contracts.Server;
using MQTTnet;
using MQTTnet.Server;

namespace JL.IotEdge.Mqtt.Application.Server;

public class MqttServiceBase : IMqttService
{
    public MqttServer MqttServer { get; private set; }

    public MqttServiceBase()
    {
    }

    public virtual void ConfigureMqttServer(MqttServer mqttServer)
    {
        MqttServer = mqttServer;
    }

    protected virtual async Task<MqttClientStatus?> GetClientStatusAsync(string clientId)
    {
        var allClientStatuses = await MqttServer.GetClientsAsync();
        return allClientStatuses.FirstOrDefault(cs => cs.Id == clientId);
    }

    protected virtual string GetClientIdFromPayload(MqttApplicationMessage message)
    {
        var payload = System.Text.Encoding.UTF8.GetString(message.Payload);
        // TODO: for JSON type data transfer get clientId from json payload
        return payload;
    }

    protected virtual async Task DisconnectClientAsync(string clientId)
    {
        var clientStatus = await GetClientStatusAsync(clientId);
        if (clientStatus != null)
        {
            await clientStatus.DisconnectAsync();
        }
    }
}