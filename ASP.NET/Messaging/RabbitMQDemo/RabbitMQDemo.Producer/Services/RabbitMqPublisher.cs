using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQDemo.Contracts.Messages;
using RabbitMQDemo.Producer.Configuration;
using RabbitMQDemo.Producer.Interfaces;
using System.Text.Json;

namespace RabbitMQDemo.Producer.Services;

/// <summary>
/// Publishes messages to RabbitMQ and manages the channel lifecycle
/// </summary>
/// <remarks>
/// Implements IHostedService to initialize the RabbitMQ channel when the application
/// starts and release it when the application stops.
/// </remarks>
/// <param name="connection">The connection to the RabbitMQ broker</param>
public class RabbitMqPublisher(IConnection connection, IOptions<RabbitMqSettings> options) 
    : IHostedService, IRabbitMqPublisher
{
    private IChannel? _channel;  // Channel for AMQP operations

    public async Task PublishAsync(DemoMessage message)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(message);
        var queueName = options.Value.QueueName;
        var channel = _channel ?? throw new InvalidOperationException("RabbitMQ channel not initialized");

        await channel.BasicPublishAsync(exchange: "", routingKey: queueName, body: body);
    }

    public async Task PublishToDirectExchangeAsync(DemoMessage message, string routingKey)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(message);
        var exchangeName = options.Value.OrdersExchangeName;
        var channel = _channel ?? throw new InvalidOperationException("RabbitMQ channel not initialized");

        await channel.BasicPublishAsync(exchange: exchangeName, routingKey: routingKey, body: body);
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        var settings = options.Value;

        // RabbitMQ: declare queue for the default exchange
        await _channel.QueueDeclareAsync(
            queue: settings.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken
        );

        // RabbitMQ: declare direct exchange
        await _channel.ExchangeDeclareAsync(
            exchange: settings.OrdersExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        // RabbitMQ: declare queues for the direct exchange (orders created and orders cancelled)
        await _channel.QueueDeclareAsync(
            queue: settings.OrdersCreatedQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken
        );
        await _channel.QueueDeclareAsync(
            queue: settings.OrdersCancelledQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken
        );

        // RabbitMQ: Bind queues to the direct exchange
        await _channel.QueueBindAsync(
            queue: settings.OrdersCreatedQueueName,
            exchange: settings.OrdersExchangeName,
            routingKey: settings.OrderCreatedRoutingKey,
            arguments: null,
            cancellationToken: cancellationToken
        );
        await _channel.QueueBindAsync(
            queue: settings.OrdersCancelledQueueName,
            exchange: settings.OrdersExchangeName,
            routingKey: settings.OrderCancelledRoutingKey,
            arguments: null,
            cancellationToken: cancellationToken
        );

    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
