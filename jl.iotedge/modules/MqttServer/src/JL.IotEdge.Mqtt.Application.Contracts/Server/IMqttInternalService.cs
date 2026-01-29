namespace JL.IotEdge.Mqtt.Application.Contracts.Server;

public interface IMqttInternalService : IMqttService
{
    Task ExecuteSystemCommandAsync();
    
    Task PublishConnectedClientsAsync();
    
    Task PublishConnectedClientsCountAsync();
    
    Task PublishDisconnectedClientsAsync();
    
    Task PublishDisconnectedClientsCountAsync();
    
    Task PublishClientIpAsync(string clientId);
    
    Task PublishClientConnectedTimeAsync(string clientId);
}