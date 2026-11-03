using FactoryMethod.Refactored.Interfaces;

namespace FactoryMethod.Refactored.Notifications;

public class SmsNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("SMS sent!");
    }
}
