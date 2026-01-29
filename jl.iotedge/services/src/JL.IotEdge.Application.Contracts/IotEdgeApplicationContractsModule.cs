using JL.IotEdge.Mqtt.Application.Contracts;
using Volo.Abp.Account;
using Volo.Abp.Application;
using Volo.Abp.Authorization;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;

namespace JL.IotEdge
{
    [DependsOn(
        typeof(IotEdgeDomainSharedModule),
        typeof(AbpObjectExtendingModule),
        typeof(AbpDddApplicationContractsModule),
        typeof(AbpAuthorizationModule),
        typeof(AbpAccountApplicationContractsModule),
        typeof(AbpIdentityApplicationContractsModule),
        typeof(AbpPermissionManagementApplicationContractsModule),
        typeof(AbpSettingManagementApplicationContractsModule)
        //typeof(MqttApplicationContractsModule)
    )]
    public class IotEdgeApplicationContractsModule : AbpModule
    {
        public override void PreConfigureServices(ServiceConfigurationContext context)
        {
            IotEdgeDtoExtensions.Configure();
        }
    }
}
