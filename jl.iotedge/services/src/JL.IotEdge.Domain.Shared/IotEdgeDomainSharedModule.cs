
using JL.IotEdge.Localization;

namespace JL.IotEdge
{
    [DependsOn(
    typeof(AbpAuditLoggingDomainSharedModule),
    typeof(AbpIdentityDomainSharedModule),
    typeof(AbpPermissionManagementDomainSharedModule),
    typeof(AbpSettingManagementDomainSharedModule)
    )]
    public class IotEdgeDomainSharedModule : AbpModule
    {
        public override void PreConfigureServices(ServiceConfigurationContext context)
        {
            IotEdgeGlobalFeatureConfigurator.Configure();
            IotEdgeModuleExtensionConfigurator.Configure();
        }

        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpVirtualFileSystemOptions>(options => { 
                options.FileSets.AddEmbedded<IotEdgeDomainSharedModule>(IotEdgeDomainSharedConsts.NameSpace);
            });

            Configure<AbpLocalizationOptions>(options =>
            {
                options.Resources
                    .Add<IotEdgeResource>(IotEdgeDomainSharedConsts.DefaultCultureName)
                    .AddVirtualJson("/Localization/IotEdge");
 
                options.DefaultResourceType = typeof(IotEdgeResource);
            });

            Configure<AbpExceptionLocalizationOptions>(
                options => {
                    options.MapCodeNamespace(IotEdgeDomainSharedConsts.NameSpace, typeof(IotEdgeResource));
                    options.MapCodeNamespace(IotEdgeDomainSharedConsts.NameSpace+ ".BasicManagement", typeof(IotEdgeResource));
                    options.MapCodeNamespace(IotEdgeDomainSharedConsts.NameSpace+ ".DataDictionaryManagement", typeof(IotEdgeResource));
                });
        }
    }
}