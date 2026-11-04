using Decorator.Refactored.Interfaces;

namespace Decorator.Refactored.Decorators;

// Each decortator receives (wraps) an object that implements INotificationService,
// and also implements the same interface
public abstract class NotificationDecorator(INotificationService notificationService) : INotificationService
{
    public virtual void Send(string message)
    {
        notificationService.Send(message);
    }
}