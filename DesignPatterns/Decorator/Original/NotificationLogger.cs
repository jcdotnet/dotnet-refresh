namespace Decorator.Original;

public class NotificationLogger
{
    public void Log(string message)
    {
        Console.WriteLine($"Logging notification: {message}");
    }
}
