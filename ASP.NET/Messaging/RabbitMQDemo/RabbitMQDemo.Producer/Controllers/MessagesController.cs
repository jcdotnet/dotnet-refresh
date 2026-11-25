using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RabbitMQDemo.Contracts.Messages;
using RabbitMQDemo.Producer.Dtos;
using RabbitMQDemo.Producer.Interfaces;

namespace RabbitMQDemo.Producer.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MessagesController(IRabbitMqPublisher publisher) : ControllerBase
{
    /// <summary>
    /// Publishes a message through the default exchange to the configured queue
    /// </summary>
    /// <param name="request">The message data to publish.</param>
    /// <returns>A 202 response containing the message identifier</returns>
    [HttpPost]
    public async Task<IActionResult> Publish([FromBody] PublishMessageRequest request)
    {
        var message = new DemoMessage
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            CreatedAt= DateTime.UtcNow
        };

        await publisher.PublishAsync(message);

        return Accepted(new { message.Id }); // 202
    }

    /// <summary>
    ///  Publishes a message through the Direct Exchange using the specified routing key.
    /// </summary>
    /// <param name="routingKey">The routing key to route the message to the appropriate queue</param>
    /// <param name="request">The message data to publish</param>
    /// <returns>A 202 response containing the message identifier</returns>
    [HttpPost("{routingKey}")]
    public async Task<IActionResult> PublishToDirectExchange([FromBody] PublishMessageRequest request,
        string routingKey
    )
    {
        var message = new DemoMessage
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            CreatedAt = DateTime.UtcNow
        };

        await publisher.PublishToDirectExchangeAsync(message, routingKey);

        return Accepted(new { message.Id }); // 202
    }
}
