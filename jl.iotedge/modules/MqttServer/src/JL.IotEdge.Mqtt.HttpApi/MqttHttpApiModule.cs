using JL.IotEdge.Mqtt.Application.Contracts;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace JL.IotEdge.Mqtt.HttpApi;

[DependsOn(
    typeof(AbpAspNetCoreMvcModule),
    typeof(MqttApplicationContractsModule)
)]
public class MqttHttpApiModule: AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
 
    }
    
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        //Configure<AbpLocalizationOptions>(options =>
        //{
 
        //});
    }
}