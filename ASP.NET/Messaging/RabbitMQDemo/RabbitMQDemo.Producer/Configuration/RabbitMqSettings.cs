namespace RabbitMQDemo.Producer.Configuration;

public class RabbitMqSettings
{
    public string HostName { get; set; } = string.Empty;
    public int Port { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string VirtualHost { get; set; } = "/";
    public string QueueName { get; set; } = string.Empty;

    public string OrdersExchangeName { get; set; } = string.Empty;
    public string OrdersCreatedQueueName { get; set; } = string.Empty;
    public string OrdersCancelledQueueName { get; set; } = string.Empty;
    public string OrderCreatedRoutingKey { get; set; } = string.Empty;
    public string OrderCancelledRoutingKey { get; set; } = string.Empty;

}
