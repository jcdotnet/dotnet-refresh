using System.Net.WebSockets;
using WebSocketChatDemo.Interfaces;

namespace WebSocketChatDemo.Services;

public class ChatService : IChatService
{
    private readonly List<WebSocket> _connections = [];

    private readonly Lock _connectionLock = new();

    public async Task HandleConnectionAsync(WebSocket webSocket, CancellationToken cancellationToken)
    {
        lock(_connectionLock)
        {
            _connections.Add(webSocket);
        }
        Console.WriteLine("WebSocket connection created");

        try
        {
            await ReceiveMessagesAsync(webSocket, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            Console.WriteLine("OperationCanceledException: WebSocket connection interrupted");
        }
        catch (WebSocketException ex)
        {
            Console.WriteLine($"WebScocketException: WebSocket connection interrupted: {ex.Message}");
        }
        finally
        {
            lock(_connectionLock)
            {
                _connections.Remove(webSocket);
            }
            Console.WriteLine("WebSocket client disconnected");
        }
    }

    private async Task ReceiveMessagesAsync(WebSocket webSocket, CancellationToken cancellationToken)
    {
        var buffer = new byte[1024 * 4]; // 4 Kb

        // Receive loop for each connected client
        while (webSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            // Receive text messages sent by clients (reads buffer size, not message size)
            var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);

            // Check the type of the received message
            if (result.MessageType == WebSocketMessageType.Binary)
            {
                if (webSocket.State == WebSocketState.Aborted) break;
                await webSocket.CloseAsync(WebSocketCloseStatus.InvalidMessageType,
                   "Connection closed by the server (Invalid Message Type)",
                   cancellationToken);
                break;
            }
            else if (result.MessageType == WebSocketMessageType.Close)
            {
                if (webSocket.State == WebSocketState.Aborted) break;
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure,
                    "Connection closed by the client",
                    cancellationToken);
                break;
            }

            // Process the received text message
            using var messageStream = new MemoryStream();

            messageStream.Write(buffer, 0, result.Count);

            while (!result.EndOfMessage)
            {
                result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);

                messageStream.Write(buffer, 0, result.Count);
            }

            // Two possible approaches to handling messages here on the server:
            //
            // 1) Relay: we simply forward the messages as received, without interpreting them:
            // await BroadcastMessageAsync(webSocket, messageStream.ToArray(), cancellationToken);
            //
            // 2) Message processing: we deserialize the incoming message into our Dto objects,
            // identify its type and process it accordingly before broadcasting it.

            // For this demo, we're going to use the first approach (Relay):

            // Broadcast the message to other clients
            await BroadcastMessageAsync(webSocket, messageStream.ToArray(), cancellationToken);
        }
    }

    private async Task BroadcastMessageAsync(WebSocket sender, byte[] message,
        CancellationToken cancellationToken)
    {
        List<WebSocket> connectionsCopy;

        lock (_connectionLock)
        {
            connectionsCopy = _connections.ToList();
        }

        foreach (var connection in connectionsCopy)
        {
            if (connection != sender)
            {
                // New scenario with connectionsCopy:
                // connectionsCopy contains A, B and C. B disconnects, but B is still in connectionsCopy
                // SendAsync will fail, so we should check whether the connection is open before sending 
                if (connection.State == WebSocketState.Open)
                {
                    // Maybe we should also handle a WebSocketException here,
                    // in case the client disconnects between the state check and the SendAsync call
                    await connection.SendAsync(message, WebSocketMessageType.Text, true, cancellationToken);
                }
            }
        }
    }
}
