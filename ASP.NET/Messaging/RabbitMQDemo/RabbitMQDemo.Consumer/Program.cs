using RabbitMQDemo.Consumer;
using RabbitMQDemo.Consumer.Configuration;

var builder = Host.CreateApplicationBuilder(args);

// RabbitMQ: register settings
builder.Services.Configure<RabbitMqSettings>(builder.Configuration.GetSection("RabbitMQ"));

// register worker
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
