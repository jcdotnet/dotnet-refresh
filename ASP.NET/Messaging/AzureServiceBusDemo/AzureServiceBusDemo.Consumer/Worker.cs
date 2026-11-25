using Azure.Messaging.ServiceBus;
using AzureServiceBusDemo.Consumer.Configuration;
using AzureServiceBusDemo.Contracts.Messages;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace AzureServiceBusDemo.Consumer;

public class Worker(ServiceBusClient serviceBusClient,
    IOptions<AzureServiceBusSettings> options,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var serviceBusProcessor = serviceBusClient.CreateProcessor(
            settings.QueueName,
            new ServiceBusProcessorOptions
            {
                AutoCompleteMessages = false // we want to handle message settlement manually
            }
        );

        serviceBusProcessor.ProcessMessageAsync += ProcessMessageAsync;
        serviceBusProcessor.ProcessErrorAsync += ProcessErrorAsync;

        // Start processing incoming messages
        await serviceBusProcessor.StartProcessingAsync(stoppingToken);

        logger.LogInformation("Listening for messages...");

        // Keep the worker alive until cancellation
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        var message = JsonSerializer.Deserialize<OrderMessage>(
            args.Message.Body
        ) ?? throw new InvalidOperationException("Could not deserialize message");

        // Process message
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Processing message {Id}: {Content}",
                message.Id,
                message.Content);
        }

        // Complete message (equivalent of RabbitMQ message acknowledgement)
        await args.CompleteMessageAsync(args.Message);
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        logger.LogError(args.Exception, "Error processing message");

        return Task.CompletedTask;
    }
}
