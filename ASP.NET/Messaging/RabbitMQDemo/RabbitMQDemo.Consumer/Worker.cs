using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQDemo.Consumer.Configuration;
using RabbitMQDemo.Contracts.Messages;
using System.Text.Json;

namespace RabbitMQDemo.Consumer;

public class Worker(ILogger<Worker> logger, IOptions<RabbitMqSettings> options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var connectionFactory = new ConnectionFactory
        {
            HostName = settings.HostName,
            UserName = settings.UserName,
            Password = settings.Password,
            VirtualHost = settings.VirtualHost,

            ClientProvidedName = "RabbitMQDemo.Producer"
        };

        // Conenction to the RabbitMQ broker
        await using var connection = await connectionFactory.CreateConnectionAsync(
            cancellationToken: stoppingToken
        );
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        // RabbitMQ: configure consumer
        var consumer = new AsyncEventingBasicConsumer(channel);

        // RabbitMQ: listening for incoming messages
        consumer.ReceivedAsync += async (sender, eventArgs) =>
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Message received from exchange {Exchange} with routing key {RoutingKey}",
                eventArgs.Exchange, eventArgs.RoutingKey);
            }
            var message = JsonSerializer.Deserialize<DemoMessage>(eventArgs.Body.Span)
                ?? throw new InvalidOperationException("Could not deserialize message");

            // Process message
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Processing message {Id}: {Content}", message.Id, message.Content);
            }

            // Acknowledging message  
            await channel.BasicAckAsync(deliveryTag: eventArgs.DeliveryTag, multiple: false);
        };

        // RabbitMQ: start consuming messages
        await channel.BasicConsumeAsync(
            queue: settings.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        await channel.BasicConsumeAsync(
            queue: settings.OrdersCreatedQueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        await channel.BasicConsumeAsync(
            queue: settings.OrdersCancelledQueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        logger.LogInformation("Listening for messages...");

        // Keep the worker alive while RabbitMQ delivers messages through the consumer callback
        // Task.Delay suspends asynchronously until cancellation
        await Task.Delay(Timeout.Infinite, stoppingToken);

        //while (!stoppingToken.IsCancellationRequested)
        //{
        //if (logger.IsEnabled(LogLevel.Information))
        //{
        //    logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
        //}
        //await Task.Delay(1000, stoppingToken);
        //}
    }
}
