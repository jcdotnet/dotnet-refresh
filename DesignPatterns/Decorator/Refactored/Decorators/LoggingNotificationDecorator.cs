using Decorator.Refactored.Interfaces;

namespace Decorator.Refactored.Decorators;

public class LoggingNotificationDecorator(INotificationService notificationService) : 
    NotificationDecorator(notificationService)
{

    public override void Send(string message)
    {
        Console.WriteLine($"Logging notification: {message}");
        base.Send(message);
    }
}
