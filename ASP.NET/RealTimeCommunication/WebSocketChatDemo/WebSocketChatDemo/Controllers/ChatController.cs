using Microsoft.AspNetCore.Mvc;
using WebSocketChatDemo.Interfaces;

namespace WebSocketChatDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ChatController(IChatService chatService) : ControllerBase
{
    [HttpGet("ws")]
    public async Task Connect()
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using var webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();

        await chatService.HandleConnectionAsync(webSocket, HttpContext.RequestAborted);
    }
}
