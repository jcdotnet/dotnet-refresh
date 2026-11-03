using FactoryMethod.Refactored.Interfaces;
using FactoryMethod.Refactored.Notifications;

namespace FactoryMethod.Refactored.Factories;

class EmailNotificationFactory : NotificationFactory
{
    public override INotification Create()
    {
        return new EmailNotification();
    }
}
