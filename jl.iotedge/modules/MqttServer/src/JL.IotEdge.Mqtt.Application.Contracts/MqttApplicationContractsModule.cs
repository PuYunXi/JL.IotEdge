using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace JL.IotEdge.Mqtt.Application.Contracts;

[DependsOn(typeof(AbpDddApplicationContractsModule))]
public class MqttApplicationContractsModule : AbpModule
{
    
}