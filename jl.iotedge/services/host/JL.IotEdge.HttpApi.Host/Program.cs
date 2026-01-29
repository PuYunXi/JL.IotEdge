using JL.IotEdge.Mqtt.Application.Contracts.Options;
using Serilog.Events;
using MQTTnet.AspNetCore;
using Figgle;

namespace JL.IotEdge
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //             Log.Logger = new LoggerConfiguration()
            // #if DEBUG
            //                 .MinimumLevel.Debug()
            // #else
            //     .MinimumLevel.Information()
            // #endif
            //                 .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            //                 .Enrich.FromLogContext()
            //                 .WriteTo.Async(c => c.File("Logs/logs.log", outputTemplate: "{Timestamp:HH:mm} || {Level} || {SourceContext:l} || {Message} || {Exception} ||end {NewLine}"))
            //                 .CreateLogger();
            
            Console.WriteLine(FiggleFonts.Standard.Render("IotEdge"));
            CreateHostBuilder(args).Build().Run();
        }

        private static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.ConfigureKestrel((context, options) =>
                    {
                        options.Limits.MaxRequestBodySize = int.MaxValue;
                        // var configuration = new ConfigurationBuilder().SetBasePath(Environment.CurrentDirectory)
                        //    .AddJsonFile("appsettings.json")
                        //    .Build();
                        // var mqttServerOptions = configuration.GetSection("MqttServer").Get<IotEdgeMqttServerOptions>();
                        // options.ListenAnyIP(port: mqttServerOptions.Port, opts => opts.UseMqtt());
                        // options.ListenAnyIP(mqttServerOptions.WebSocketPort); 
                    });
                    webBuilder.UseStartup<Startup>();
                })
                .UseSerilog(
                    (context, loggerConfiguration) =>
                    {
                        loggerConfiguration
                            .ReadFrom.Configuration(context.Configuration)
                            .Enrich.FromLogContext();
                    }
                ).UseAutofac();
    }
}
