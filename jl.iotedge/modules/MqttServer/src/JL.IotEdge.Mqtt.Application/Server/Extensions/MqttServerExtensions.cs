using JL.IotEdge.Mqtt.Application.Contracts;
using JL.IotEdge.Mqtt.Application.Contracts.Server;
using MQTTnet;
using MQTTnet.Server;

namespace JL.IotEdge.Mqtt.Application.Server.Extensions;

public static class MqttServerExtensions
{
    public static void PublishByHub(this MqttServer mqttServer, string topic, string payload)
    {
        ArgumentNullException.ThrowIfNull(topic);

        mqttServer.PublishByHub(new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .Build());
    }

    public static void PublishByHub(this MqttServer mqttServer, MqttApplicationMessage mqttApplicationMessage)
    {
        ArgumentNullException.ThrowIfNull(mqttServer);
        ArgumentNullException.ThrowIfNull(mqttApplicationMessage);

        mqttServer.InjectApplicationMessage(new InjectedMqttApplicationMessage(mqttApplicationMessage)
        {
            SenderClientId = MqttServiceConsts.IotEdgeMqttClientId
        });

    }
}