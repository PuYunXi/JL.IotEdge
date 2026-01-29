using JL.IotEdge.AspNetCore.Filters;
using JL.IotEdge.Core;
using JL.IotEdge.Devices;
using JL.IotEdge.Extensions;
using JL.IotEdge.Localization;
using JL.IotEdge.Mqtt.Application;
using JL.IotEdge.Mqtt.AspNetCore;
using JL.IotEdge.Mqtt.AspNetCore.Extensions;
using JL.IotEdge.Mqtt.HttpApi;
using Microsoft.AspNetCore.Cors;
using Microsoft.Extensions.FileProviders;
using MQTTnet.AspNetCore;
using Volo.Abp.AspNetCore.Mvc.AntiForgery;
using Volo.Abp.AspNetCore.SignalR;
using Volo.Abp.Autofac;
using Volo.Abp.Localization;
using Volo.Abp.Swashbuckle;
using Volo.Abp.Uow;

namespace JL.IotEdge
{
    [DependsOn(
        typeof(IotEdgeHttpApiModule),
        typeof(AbpAspNetCoreMvcUiMultiTenancyModule),
        typeof(IotEdgeEntityFrameworkCoreModule),
        typeof(AbpAspNetCoreAuthenticationJwtBearerModule),
        typeof(AbpAspNetCoreSerilogModule),
        typeof(AbpAccountWebModule),
        typeof(IotEdgeApplicationModule),
        typeof(AbpAspNetCoreMvcUiBasicThemeModule),
        typeof(AbpSwashbuckleModule),
        typeof(AbpAutofacModule),
       // typeof(MqttApplicationModule),
        //typeof(MqttHttpApiModule),
        //typeof(MqttAspNetCoreModule),
        typeof(AbpAspNetCoreSignalRModule)
    )]
    public partial class IotEdgeHttpApiHostModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();
            ConfigureSwaggerServices(context);
            ConfigureJwtAuthentication(context, configuration);
            ConfigureIdentity(context);
            ConfigureAuditLog(context);
            ConfigureAbpExceptions(context);
            Configure<AbpUnitOfWorkDefaultOptions>(options =>
            {
                options.TransactionBehavior = UnitOfWorkTransactionBehavior.Disabled;
            });
            
            ConfigureConventionalControllers();//接口从service层暴露
         
            ConfigAntiForgery();
            ConfigureLocalization();
            ConfigureCors(context);

            //ConfigureMqttServer(context);

            ConfigurationSignalR(context);
            
            ConfigureBackgroundService(context);
        }

        public override void OnApplicationInitialization(ApplicationInitializationContext context)
        {
            var app = context.GetApplicationBuilder();
            var configuration = context.GetConfiguration();
            app.UseIotEdgeRequestLocalization();
            app.UseCorrelationId();
            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Vue")),
                RequestPath = "/Vue" // 指定URL路径来访问外部静态文件
            });

            app.UseRouting();
            app.UseCors(IotEdgeHttpApiHostConst.DefaultCorsPolicyName);
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSwagger();
            app.UseAbpSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/IotEdge/swagger.json", "IotEdge API");
                options.DocExpansion(DocExpansion.None);
                options.DefaultModelsExpandDepth(-1);
            });

            app.UseAuditing();
            app.UseAbpSerilogEnrichers();
            app.UseUnitOfWork();
            app.UseConfiguredEndpoints();

            // app.UseIotEdgeMqttServer((mqttServer) =>
            // {
            //     app.UseEndpoints(endpoint =>
            //     {
            //         // endpoint.MapMqtt("/mqtt");
            //         endpoint.MapConnectionHandler<MqttConnectionHandler>(
            //             "/mqtt", // 设置MQTT的访问地址: localhost:端口/mqtt
            //             httpConnectionDispatcherOptions => httpConnectionDispatcherOptions.WebSockets.SubProtocolSelector =
            //                 protocolList => protocolList.FirstOrDefault() ?? string.Empty); // MQTT 支持 HTTP WebSockets
            //     });
            // });
            
            context.ConfigureAppFolders();
      
            var deviceManager = context.ServiceProvider.GetService<DeviceManager>();
            deviceManager.InitAllDriver();
            deviceManager.InitAllHandler();
            deviceManager.InitAllDeviceThread();
        }
        
        /// <summary>
        /// 接口可以从Service层暴露
        /// </summary>
        private void ConfigureConventionalControllers()
        {
            Configure<AbpAspNetCoreMvcOptions>(options =>
            {
                options.ConventionalControllers.Create(typeof(IotEdgeApplicationModule).Assembly
                    //options => { options.RootPath = "app"; }
                );
            });
        }
 
        /// <summary>
        /// 异常处理
        /// </summary>
        private void ConfigureAbpExceptions(ServiceConfigurationContext context)
        {
            context.Services.AddMvc
            (
                options =>
                {
                    options.Filters.Add(typeof(IotEdgeExceptionFilter));
                    options.Filters.Add(typeof(IotEdgeResultFilter));
                }
            );
        }

        private void ConfigAntiForgery()
        {
            Configure<AbpAntiForgeryOptions>(options => { options.AutoValidate = false; });
        }
        
        /// <summary>
        /// 多语言配置
        /// </summary>
        private void ConfigureLocalization()
        {
            Configure<AbpLocalizationOptions>(options =>
            {
                options.Languages.Add(new LanguageInfo("en-GB", "en-GB", "English (UK)"));
                options.Languages.Add(new LanguageInfo("zh-Hans", "zh-Hans", "简体中文"));
            });
        }
        
        /// <summary>
        /// 配置跨域
        /// </summary>
        private void ConfigureCors(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();
            context.Services.AddCors(options =>
            {
                options.AddPolicy(IotEdgeHttpApiHostConst.DefaultCorsPolicyName, builder =>
                {
                    builder
                        .WithOrigins(
                            configuration["App:CorsOrigins"]
                                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                                .Select(o => o.RemovePostFix("/"))
                                .ToArray()
                        )
                        .WithAbpExposedHeaders()
                        .SetIsOriginAllowedToAllowWildcardSubdomains()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()
                        .SetPreflightMaxAge((TimeSpan.FromHours(24)));
                });
            });
        }

        // private void ConfigureMqttServer(ServiceConfigurationContext context)
        // {
        //     context.Services.AddIotEdgeMqttServer(builder =>
        //     {
        //         builder.WithDefaultEndpoint();
        //     });
        // }

    }
}