using Azure.Messaging.ServiceBus;
using AzureServiceBusDemo.Producer.Configuration;
using AzureServiceBusDemo.Producer.Interfaces;
using AzureServiceBusDemo.Producer.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Azure Service Bus: Settings
builder.Services.Configure<AzureServiceBusSettings>(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("AzureServiceBus") ?? string.Empty;
    options.QueueName = builder.Configuration["AzureServiceBus:QueueName"] ?? string.Empty;
});

// Azure Service Bus: ServiceBusClient (manages the connection to Azure Service Bus)
builder.Services.AddSingleton(provider =>
{
    var settings = provider.GetRequiredService<IOptions<AzureServiceBusSettings>>().Value;

    return new ServiceBusClient(settings.ConnectionString);
});

// Azure Service Bus: ServiceBusSender (sends messages to a specific queue)
builder.Services.AddSingleton(provider =>
{
    var settings = provider.GetRequiredService<IOptions<AzureServiceBusSettings>>().Value;
    var client = provider.GetRequiredService<ServiceBusClient>();

    return client.CreateSender(settings.QueueName);
});

builder.Services.AddSingleton<IAzureServiceBusPublisher, AzureServiceBusPublisher>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
