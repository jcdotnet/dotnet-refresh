namespace Decorator.Original;

public  class NotificationService
{
    public void Send(string message)
    {
        Console.WriteLine("The message below has been sent");
        Console.WriteLine(message);
    }
}
