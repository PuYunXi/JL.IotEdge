using MQTTnet.Server;

namespace JL.IotEdge.Mqtt.AspNetCore.Server;

public interface IIotEdgeMqttServer
{
    MqttServer MqttServer { get; }
    void ConfigureMqttServer(MqttServer mqttServer);
}