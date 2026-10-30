using DIP.Interfaces;

namespace DIP.Services;

public class EmailSender : IMessageSender
{
    public void Send(string message) => Console.WriteLine($"Message sent! {message}");
  
}
