using JL.IotEdge.Mqtt.Application.Contracts;
using JL.IotEdge.Mqtt.Application.Contracts.Server;

namespace JL.IotEdge.Mqtt.Application.Topics;

public class MqttTopicHelper
{
    public static bool IsSystemTopic(string topic)
    {
        return topic.StartsWith(BrokerTopics.SysTopicPrefix, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsBrokerItself(string clientId)
    {
        return clientId == MqttServiceConsts.IotEdgeMqttClientId;
    }
}