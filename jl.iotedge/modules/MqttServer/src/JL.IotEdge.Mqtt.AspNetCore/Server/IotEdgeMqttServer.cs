using JL.IotEdge.Mqtt.Application.Contracts.Server;
using MQTTnet.Server;
using Volo.Abp.DependencyInjection;

namespace JL.IotEdge.Mqtt.AspNetCore.Server;

public class IotEdgeMqttServer : IIotEdgeMqttServer, ISingletonDependency
{
    private readonly IMqttServerService _mqttServerService;

    public MqttServer MqttServer { get; private set; }
    

    public IotEdgeMqttServer(IMqttServerService mqttServerService)
    {
        _mqttServerService = mqttServerService;
    }
    
    public void ConfigureMqttServer(MqttServer mqttServer)
    {
        MqttServer = mqttServer;
        _mqttServerService.ConfigureMqttService(mqttServer);

        // 其它配置
        // ......
    } 
}