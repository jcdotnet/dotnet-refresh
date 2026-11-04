using Decorator.Refactored.Interfaces;

namespace Decorator.Refactored.Decorators;

public class EncryptionNotificationDecorator(INotificationService notificationService) :
    NotificationDecorator(notificationService)
{

    public override void Send(string message)
    {
        var encryptedMessage = new string([.. message.Select(c => (char)(c + 3))]);
        base.Send(encryptedMessage);
    }
}
