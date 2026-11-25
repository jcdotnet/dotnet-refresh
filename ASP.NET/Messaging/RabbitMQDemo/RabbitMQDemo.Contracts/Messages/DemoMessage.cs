namespace RabbitMQDemo.Contracts.Messages;

public class DemoMessage
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
