using FactoryMethod.Refactored.Factories;

namespace FactoryMethod.Refactored;

// DI is used to provide a notification factory to this class
public class NotificationService(NotificationFactory notificationFactory)
{
    public void SendNotification(string message)
    {
        var notification = notificationFactory.Create();
        notification.Send(message);
    }
}
