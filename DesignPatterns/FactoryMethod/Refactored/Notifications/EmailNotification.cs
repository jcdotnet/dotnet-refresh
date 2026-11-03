using FactoryMethod.Refactored.Interfaces;

namespace FactoryMethod.Refactored.Notifications;

public class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("Email sent!");
    }
}
