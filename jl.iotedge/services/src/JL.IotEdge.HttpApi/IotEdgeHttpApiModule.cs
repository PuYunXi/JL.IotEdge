using JL.IotEdge.Localization;
using JL.IotEdge.Mqtt.HttpApi;

namespace JL.IotEdge
{
    [DependsOn(
        typeof(IotEdgeApplicationContractsModule)
        //typeof(MqttHttpApiModule)
        )]
    public class IotEdgeHttpApiModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            ConfigureLocalization();
        }

        private void ConfigureLocalization()
        {
            Configure<AbpLocalizationOptions>(options =>
            {
                options.Resources
                    .Get<IotEdgeResource>()
                    .AddBaseTypes(
                        typeof(AbpUiResource)
                    );
            });
        }
    }
}
