using Observer.Refactored.Interfaces;

namespace Observer.Refactored.Models;

public class Product : ISubject
{
    private readonly List<IObserver> _observers = new();

    public required string Name { get; set; }
    public bool IsAvailable {
        get;
        set
        {
            if (field == value) return; // Do not notify

            field = value;
            if (value) Notify(); // Notify when the product becomes available
        }
    }

    public void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(Name);
        }  
    }

    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }
}
