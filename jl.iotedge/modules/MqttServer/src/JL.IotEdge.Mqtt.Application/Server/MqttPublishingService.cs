using System.Text;
using JL.IotEdge.Mqtt.Application.Contracts.Server;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Server;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus.Distributed;

namespace JL.IotEdge.Mqtt.Application.Server;

    [ExposeServices(typeof(IMqttPublishingService), typeof(IMqttService))]
    public class MqttPublishingService : MqttServiceBase, IMqttPublishingService, ISingletonDependency
    {
        private readonly ILogger<MqttPublishingService> _logger;
        private readonly IDistributedEventBus _distributedEventBus;

        public MqttPublishingService(
            ILogger<MqttPublishingService> logger,
            IDistributedEventBus distributedEventBus)
           : base()
        {
            _logger = logger;
            _distributedEventBus = distributedEventBus;
        }

        public override void ConfigureMqttServer(MqttServer mqttServer)
        {
            base.ConfigureMqttServer(mqttServer);

            MqttServer.InterceptingPublishAsync += InterceptingPublishHandlerAsync;
        }

        private async Task InterceptingPublishHandlerAsync(InterceptingPublishEventArgs eventArgs)
        {
            var topic = eventArgs.ApplicationMessage.Topic;

            _logger.LogDebug($"'{eventArgs.ClientId}' published '{eventArgs.ApplicationMessage.Topic}' > '{Encoding.UTF8.GetString(eventArgs.ApplicationMessage.Payload ?? new byte[0])}'");
        }
    }