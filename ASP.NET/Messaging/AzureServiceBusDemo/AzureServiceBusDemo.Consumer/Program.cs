using Azure.Messaging.ServiceBus;
using AzureServiceBusDemo.Consumer;
using AzureServiceBusDemo.Consumer.Configuration;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

// Add Azure Service Bus settings and client to the DI container
builder.Services.Configure<AzureServiceBusSettings>(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("AzureServiceBus") ?? string.Empty;
    options.QueueName = builder.Configuration["AzureServiceBus:QueueName"] ?? string.Empty;
});

builder.Services.AddSingleton(provider =>
{
    var settings = provider.GetRequiredService<IOptions<AzureServiceBusSettings>>().Value;

    return new ServiceBusClient(settings.ConnectionString);
});

// Add worker to the container
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
