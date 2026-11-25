using RabbitMQDemo.Contracts.Messages;

namespace RabbitMQDemo.Producer.Interfaces;

public interface IRabbitMqPublisher
{
    Task PublishAsync(DemoMessage message);
    Task PublishToDirectExchangeAsync(DemoMessage message, string routingKey);
}
