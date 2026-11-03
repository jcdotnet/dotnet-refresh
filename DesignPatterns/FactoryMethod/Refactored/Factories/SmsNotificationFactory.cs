using FactoryMethod.Refactored.Interfaces;
using FactoryMethod.Refactored.Notifications;

namespace FactoryMethod.Refactored.Factories;

public class SmsNotificationFactory : NotificationFactory
{
    public override INotification Create()
    {
        return new SmsNotification();
    }
}
