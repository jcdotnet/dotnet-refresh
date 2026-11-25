using AzureServiceBusDemo.Contracts.Messages;
using AzureServiceBusDemo.Producer.Dtos;
using AzureServiceBusDemo.Producer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AzureServiceBusDemo.Producer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController(IAzureServiceBusPublisher publisher) : ControllerBase
{
    /// <summary>
    /// Publishes an order message to the configured Azure Service Bus queue
    /// </summary>
    /// <param name="request">The order data to publish.</param>
    /// <returns>A 202 response containing the message identifier.</returns>
    [HttpPost]
    public async Task<IActionResult> Publish([FromBody] PublishOrderRequest request)
    {
        var message = new OrderMessage
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            CreatedAt = DateTime.UtcNow
        };

        await publisher.PublishAsync(message);

        return Accepted(new { message.Id });
    }
}
