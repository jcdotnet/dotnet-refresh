using FactoryMethod.Original.Models;

namespace FactoryMethod.Original;

public class NotificationService
{
    public void SendNotification(NotificationType notificationType, string message)
    {
        switch (notificationType)
        {
            case NotificationType.Email:
                new EmailNotification().Send(message);
                break;
            case NotificationType.SMS:
                new SmsNotification().Send(message);
                break;
            case NotificationType.Push:
                new PushNotification().Send(message);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(notificationType), "Unsupported notification type.");
        }
    }
}
