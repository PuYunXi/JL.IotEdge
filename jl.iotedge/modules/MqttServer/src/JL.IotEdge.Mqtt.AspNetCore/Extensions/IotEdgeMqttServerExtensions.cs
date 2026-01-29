using JL.IotEdge.Mqtt.AspNetCore.Server;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet.AspNetCore;
using MQTTnet.Server;

namespace JL.IotEdge.Mqtt.AspNetCore.Extensions;

public static class IotEdgeMqttServerExtensions
{
    public static void AddIotEdgeMqttServer(this IServiceCollection services,Action<AspNetMqttServerOptionsBuilder> configure)
    {
        services.AddHostedMqttServerWithServices(builder => { configure(builder); });
        services.AddMqttConnectionHandler();
        services.AddConnections();
        services.AddMqttTcpServerAdapter();
        services.AddMqttWebSocketServerAdapter();
    }

    public static void UseIotEdgeMqttServer(this IApplicationBuilder app, Action<MqttServer>? configure)
    {
        app.UseMqttServer(mqttServer =>
        {
            app.ApplicationServices.GetRequiredService<IIotEdgeMqttServer>()
                .ConfigureMqttServer(mqttServer);

            if (configure != null)
            {
                configure(mqttServer);
            }
        });
    }
}