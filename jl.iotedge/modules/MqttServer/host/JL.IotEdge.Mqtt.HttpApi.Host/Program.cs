using JL.IotEdge.Mqtt.HttpApi.Host;
using Serilog.Events;
using Serilog;
using MQTTnet.AspNetCore;
using JL.IotEdge.Mqtt.Application.Contracts.Options;


Log.Logger = new LoggerConfiguration()
#if DEBUG
    .MinimumLevel.Debug()
#else
            .MinimumLevel.Information()
#endif
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Async(c => c.File(GetLogFilePath()))
    .WriteTo.Async(c => c.Console())
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.AddAppSettingsSecretsJson()
                .UseAutofac()
                .UseSerilog();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();


builder.WebHost.UseKestrel((context, options) =>
{
    /* MQTT */
    var mqttServerOptions = context.Configuration.GetSection("IotEdgeMqttServer").Get<IotEdgeMqttServerOptions>();

 
    options.ListenAnyIP(port: mqttServerOptions.Port, opts => opts.UseMqtt());

    // This will allow MQTT connections based on HTTP WebSockets with URI "localhost:xxxx/mqtt"
    // See code below for URI configuration.
    options.ListenAnyIP(mqttServerOptions.WebSocketPort); // Default HTTP pipeline
 
});
await builder.AddApplicationAsync<MqttHttpApiHostModule>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
await app.InitializeApplicationAsync();
app.Run();

static string GetLogFilePath()
{
#if DEBUG
    return $"Logs/log-{DateTime.Now.ToString("yyyy-MM-dd")}.txt";
#else
        string logDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
        if (!Directory.Exists(logDirectory))
        {
            Directory.CreateDirectory(logDirectory);
        }
        string fileName = $"log-{DateTime.Now.ToString("yyyy-MM-dd")}.txt";
        return Path.Combine(logDirectory, fileName);
#endif
}

