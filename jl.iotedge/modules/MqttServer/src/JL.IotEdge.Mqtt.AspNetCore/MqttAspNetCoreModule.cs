using JL.IotEdge.Mqtt.Application.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Modularity;

namespace JL.IotEdge.Mqtt.AspNetCore;

[DependsOn(
    typeof(AbpAspNetCoreMvcModule),
    typeof(MqttApplicationContractsModule)
)]
public class MqttAspNetCoreModule: AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        ConfigureIotHubMqttServerHostHeartbeat(context);
    }
    
    private static void ConfigureIotHubMqttServerHostHeartbeat(ServiceConfigurationContext context)
    {
        // 注册 IHttpClientFactory 和 HttpClient 到依赖注入容器中，并配置一些默认行为，例如处理超时、重试策略等
        context.Services.AddHttpClient(IotEdgeMqttAspNetCoreConsts.MqttServerHostHeartbeatHttpClientName);
    }
}