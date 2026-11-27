using System.Net.WebSockets;

namespace WebSocketChatDemo.Interfaces;

public interface IChatService
{
    Task HandleConnectionAsync(WebSocket webSocket, CancellationToken cancellationToken);
}
