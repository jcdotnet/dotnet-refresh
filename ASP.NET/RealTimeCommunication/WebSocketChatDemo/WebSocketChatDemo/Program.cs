using WebSocketChatDemo.Interfaces;
using WebSocketChatDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// All clients must share the same active connections
builder.Services.AddSingleton<IChatService, ChatService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// https://learn.microsoft.com/en-us/aspnet/core/fundamentals/websockets
app.UseWebSockets();

app.MapControllers();

app.Run();
