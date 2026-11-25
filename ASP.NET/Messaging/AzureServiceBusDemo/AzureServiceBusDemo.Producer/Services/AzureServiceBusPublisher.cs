using Azure.Messaging.ServiceBus;
using AzureServiceBusDemo.Contracts.Messages;
using AzureServiceBusDemo.Producer.Interfaces;
using System.Text.Json;

namespace AzureServiceBusDemo.Producer.Services;

public class AzureServiceBusPublisher(ServiceBusSender sender) : IAzureServiceBusPublisher
{
    public async Task PublishAsync(OrderMessage message)
    {
        var body = JsonSerializer.Serialize(message); //BinaryData.FromObjectAsJson(message);
        var serviceBusMessage = new ServiceBusMessage(body)
        {
            MessageId = message.Id.ToString(),
            ContentType = "application/json"
        };

        await sender.SendMessageAsync(serviceBusMessage);
    }
}
