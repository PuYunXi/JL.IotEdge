using JL.IotEdge.Mqtt.Application;
using Volo.Abp.Account;
using Volo.Abp.Application;
using Volo.Abp.AuditLogging;
using Volo.Abp.Identity.AspNetCore;
using Volo.Abp.Identity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using JL.IotEdge.Roles;
using JL.IotEdge.ConfigurationOptions;
using Microsoft.Extensions.DependencyInjection;

namespace JL.IotEdge
{
    [DependsOn(
        typeof(IotEdgeDomainModule),
        typeof(IotEdgeApplicationContractsModule),
        typeof(AbpDddApplicationModule),
        typeof(AbpIdentityAspNetCoreModule),
        typeof(AbpAutoMapperModule),
        typeof(AbpAccountApplicationModule),
        typeof(AbpIdentityApplicationModule),
        typeof(AbpPermissionManagementApplicationModule),
        typeof(AbpSettingManagementApplicationModule),
        typeof(AbpAuditLoggingDomainModule)
        //typeof(MqttApplicationModule)
    )]
    public class IotEdgeApplicationModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpAutoMapperOptions>(options => { 
                options.AddMaps<IotEdgeApplicationModule>();
            });

            Configure<PermissionOptions>(options =>
            {
                options.Excludes.Add(IdentityPermissions.Users.ManagePermissions);
                options.Excludes.Add(IdentityPermissions.UserLookup.Default);
                options.Excludes.Add(SettingManagementPermissions.GroupName);
                options.Excludes.Add(SettingManagementPermissions.Emailing);
            });

            context.Services.Configure<JwtOptions>(context.Services.GetConfiguration().GetSection("Jwt"));

        }
    }
}