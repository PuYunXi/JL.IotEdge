using JL.IotEdge.Localization;
using Volo.Abp.AuditLogging;
using Volo.Abp.Localization.ExceptionHandling;
using Volo.Abp.PermissionManagement.Identity;
using Volo.Abp.VirtualFileSystem;

namespace JL.IotEdge
{
    [DependsOn(
        typeof(IotEdgeDomainSharedModule),
        typeof(AbpEmailingModule),
        typeof(AbpAuditLoggingDomainModule),
        typeof(AbpIdentityDomainModule),
        typeof(AbpSettingManagementDomainModule),
        typeof(AbpPermissionManagementDomainIdentityModule)
    )]
    public class IotEdgeDomainModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpAutoMapperOptions>(options => { options.AddMaps<IotEdgeDomainModule>(); });
        }
    }
}