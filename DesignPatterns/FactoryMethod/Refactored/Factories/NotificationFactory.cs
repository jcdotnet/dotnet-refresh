using FactoryMethod.Refactored.Interfaces;

namespace FactoryMethod.Refactored.Factories;

public abstract class NotificationFactory
{
    public abstract INotification Create();
}
