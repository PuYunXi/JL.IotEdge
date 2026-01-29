using JL.IotEdge.Mqtt.Application.Contracts;
using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace JL.IotEdge.Mqtt.Application;

[DependsOn(
    typeof(AbpDddApplicationModule),
    typeof(MqttApplicationContractsModule)
)]
public class MqttApplicationModule: AbpModule
{
}