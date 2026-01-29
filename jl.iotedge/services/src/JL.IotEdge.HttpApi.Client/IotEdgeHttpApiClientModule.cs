using Volo.Abp.Http.Client;

namespace JL.IotEdge
{
    [DependsOn(typeof(IotEdgeApplicationContractsModule))]
    public class IotEdgeHttpApiClientModule : AbpModule
    {
        public const string RemoteServiceName = "Default";

        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddHttpClientProxies(
                typeof(IotEdgeApplicationContractsModule).Assembly,
                RemoteServiceName
            );
        }
    }
}
