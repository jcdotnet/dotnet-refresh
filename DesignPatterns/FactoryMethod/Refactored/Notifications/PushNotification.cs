using FactoryMethod.Refactored.Interfaces;

namespace FactoryMethod.Refactored.Notifications;

public class PushNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("Push notificacion sent!");
    }
}
