using JL.IotEdge.Mqtt.Application.Contracts.Server;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet.Server;
using Volo.Abp.DependencyInjection;

namespace JL.IotEdge.Mqtt.Application.Server;

public class MqttServerService: IMqttServerService, ISingletonDependency
{ 
    private readonly IServiceProvider _serviceProvider;

    public MqttServer MqttServer { get; private set; }

    public MqttServerService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void ConfigureMqttService(MqttServer mqttServer)
    {
        MqttServer =  mqttServer;

        var mqttServices = _serviceProvider.GetServices<IMqttService>();
        foreach (var mqttService in mqttServices)
        {
            mqttService.ConfigureMqttServer(mqttServer);
        }
    }
}