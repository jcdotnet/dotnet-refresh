using AzureServiceBusDemo.Contracts.Messages;

namespace AzureServiceBusDemo.Producer.Interfaces;

public interface IAzureServiceBusPublisher
{
    Task PublishAsync(OrderMessage message);
}
