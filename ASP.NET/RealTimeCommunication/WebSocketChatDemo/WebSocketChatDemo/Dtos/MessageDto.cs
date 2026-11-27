namespace WebSocketChatDemo.Dtos;

/// <summary>
/// Represents a message exchanged between the application client and server
/// through the application-level communication protocol 
/// (not WebSocket protocol mechanisms such as handshake, Ping/Pong or Close)
/// </summary>
public record MessageDto(string MessageType, object Payload);