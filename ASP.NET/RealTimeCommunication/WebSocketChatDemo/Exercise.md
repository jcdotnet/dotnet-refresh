
# Exercise 1 — Basic WebSocket Chat

## Goal

Implement a basic real-time chat server using native WebSockets in ASP.NET Core.

Understand how to establish WebSocket connections, receive messages from multiple clients and broadcast them to other connected clients.

## Tasks

1. Configure WebSockets in the ASP.NET Core request pipeline.
2. Create an endpoint that accepts incoming WebSocket connections.
3. Check whether incoming HTTP requests are WebSocket upgrade requests.
4. Accept WebSocket connections using `AcceptWebSocketAsync()`.
5. Maintain a collection of connected clients.
6. Implement a receive loop for each connected client.
7. Receive text messages sent by clients.
8. Broadcast received messages to all other connected clients.
9. Exclude the original sender from message broadcasting.
10. Detect client disconnections and remove closed connections from the collection.
11. Release WebSocket resources when a client disconnects.

## Testing

- Connect at least two clients to the WebSocket endpoint using external WebSocket clients.
- Verify that a client can send a message and the other connected clients receive it.
- Verify that the sender does not receive its own message.
- Connect additional clients and verify that broadcasting works with multiple connections.
- Disconnect a client and verify that the remaining clients can continue exchanging messages.
- Verify that disconnected clients are removed from the active connections collection.

Postman: `wss://localhost:7256/api/chat/ws`

## Constraints

- Use native ASP.NET Core WebSockets.
- Do not use SignalR.
- Keep the implementation within a single ASP.NET Core application.
- Do not introduce additional Class Library or Contracts projects.
- Do not use message brokers such as RabbitMQ or Azure Service Bus.
- Do not implement authentication or authorization yet.
- Do not implement chat rooms or message persistence.
- Keep the implementation focused on basic connection handling and message broadcasting.

## Expected result

A working ASP.NET Core WebSocket server that accepts multiple simultaneous client connections and broadcasts messages between connected clients in real time.

# Exercise 2 — Connection Management

## Goal

Improve the WebSocket connection management to handle concurrent clients safely and reliably.

## Tasks

1. Review how connected WebSocket clients are stored and accessed.
2. Make the shared connection collection thread-safe.
3. Ensure multiple clients can send and receive messages concurrently.
4. Handle clients disconnecting while messages are being broadcast.
5. Handle connection cancellation and unexpected interruptions.
6. Ensure disconnected clients are removed from the connection collection.
7. Implement proper connection cleanup, including WebSocket closing when appropriate.

- [The lock statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock)
- Alternative: Concurrent collections

## Testing

1. Start the ASP.NET Core Web API.
2. Connect several browser clients to the server.
3. Send messages from different clients at the same time.
4. Disconnect clients while other clients are sending messages.
5. Reload a browser page to simulate an interrupted connection.
6. Check that disconnected clients are removed and that the server continues working without errors.
7. Repeat the tests to check that connection management remains reliable.

## Expected Result

The server handles multiple concurrent WebSocket connections safely, manages connection interruptions correctly and releases resources when clients disconnect.

# Exercise 3 — Message Protocol

## Introduction

Evolve the chat from plain text messages to a structured communication protocol using JSON.

Define message types and their corresponding DTOs, and establish a consistent message format between the server and clients.

# Exercise 4 — Chat Features

## Introduction

Extend the basic chat with common chat functionality.

Introduce user identification, display names and notifications when clients join or leave the chat.

# Exercise 5 — Reliability and Error Handling

## Introduction

Improve the robustness of the WebSocket server.

Handle unexpected disconnections, communication errors and edge cases during message reception and broadcasting.

# Exercise 6 — JavaScript Client Integration

## Introduction

Integrate the .NET WebSocket server with the independent JavaScript client developed in 
`javascript-refresh/real-time-comunication/websockets/chat-client`.

Verify end-to-end communication between the ASP.NET Core server and the browser, and address any integration issues.
