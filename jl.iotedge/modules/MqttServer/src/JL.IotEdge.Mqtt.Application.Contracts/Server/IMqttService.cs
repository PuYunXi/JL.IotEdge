using MQTTnet.Server;

namespace JL.IotEdge.Mqtt.Application.Contracts.Server;

public interface IMqttService
{
    protected MqttServer MqttServer { get; }
    
    /// <summary>
    /// 配置MqttServer
    /// </summary>
    /// <param name="mqttServer"></param>
    void ConfigureMqttServer(MqttServer mqttServer);
}