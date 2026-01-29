using MQTTnet.Server;

namespace JL.IotEdge.Mqtt.Application.Contracts.Server;

public interface IMqttServerService
{
    MqttServer MqttServer { get; }
    
    /// <summary>
    /// 配置MqttServer
    /// </summary>
    /// <param name="mqttServer"></param>
    void ConfigureMqttService(MqttServer mqttServer);
}