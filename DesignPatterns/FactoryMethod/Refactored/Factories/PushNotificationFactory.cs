using FactoryMethod.Refactored.Interfaces;
using FactoryMethod.Refactored.Notifications;

namespace FactoryMethod.Refactored.Factories;

public class PushNotificationFactory : NotificationFactory
{
    public override INotification Create()
    {
        return new PushNotification();
    }
}
