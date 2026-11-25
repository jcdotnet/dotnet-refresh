namespace AzureServiceBusDemo.Contracts.Messages;

public class OrderMessage
{
    public Guid Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
