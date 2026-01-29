using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace JL.IotEdge.DbMigrator
{
    [DependsOn(
        typeof(AbpAutofacModule),
        typeof(IotEdgeEntityFrameworkCoreModule),
        typeof(IotEdgeApplicationContractsModule)
        )]
    public class IotEdgeDbMigratorModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpBackgroundJobOptions>(options => options.IsJobExecutionEnabled = false);
            ConfigureLocalization();
        }
        
        /// <summary>
        /// 多语言配置
        /// </summary>
        private void ConfigureLocalization()
        {
            Configure<AbpLocalizationOptions>(options =>
            {
                options.Languages.Add(new LanguageInfo("en", "en", "English"));
                options.Languages.Add(new LanguageInfo("zh-Hans", "zh-Hans", "简体中文"));
            });
        }
    }
}
