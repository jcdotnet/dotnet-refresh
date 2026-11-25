using RabbitMQ.Client;
using RabbitMQDemo.Producer.Configuration;
using RabbitMQDemo.Producer.Interfaces;
using RabbitMQDemo.Producer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// RabbitMQ: settings
var rabbitMqSettings = builder.Configuration.GetSection("RabbitMQ").Get<RabbitMqSettings>()
    ?? throw new InvalidOperationException("RabbitMQ configuration is missing");

//builder.Services.AddSingleton(rabbitMqSettings);

// Configuring RabbitMQ settings instead 
builder.Services.Configure<RabbitMqSettings>(builder.Configuration.GetSection("RabbitMQ"));

// RabbitMQ: connection with the broker
// We can establish it in RabbitMqPublisher using options.Value for accessing the settings
var connectionFactory = new ConnectionFactory
{
    HostName = rabbitMqSettings.HostName, 
    UserName = rabbitMqSettings.UserName,
    Password = rabbitMqSettings.Password,
    VirtualHost = rabbitMqSettings.VirtualHost,
    
    ClientProvidedName = "RabbitMQDemo.Producer"
};

IConnection conn = await connectionFactory.CreateConnectionAsync();
builder.Services.AddSingleton<IConnection>(conn);

// RabbitMQ: register the publisher and manage its lifecycle through the application host
builder.Services.AddSingleton<RabbitMqPublisher>();
builder.Services.AddSingleton<IRabbitMqPublisher>(provider => provider.GetRequiredService<RabbitMqPublisher>());
builder.Services.AddHostedService(provider => provider.GetRequiredService<RabbitMqPublisher>());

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
