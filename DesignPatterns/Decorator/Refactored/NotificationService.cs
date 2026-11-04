using Decorator.Refactored.Interfaces;

namespace Decorator.Refactored;

public class NotificationService : INotificationService
{
    public void Send(string message)
    {
        Console.WriteLine("The message below has been sent");
        Console.WriteLine(message);
    }
}
