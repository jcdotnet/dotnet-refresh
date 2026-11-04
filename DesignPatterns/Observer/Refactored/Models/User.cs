using Observer.Refactored.Interfaces;

namespace Observer.Refactored.Models;

public class User : IObserver
{
    public required string Name { get; set; }

    public void Update(string productName)
    {
        Console.WriteLine($"{Name} was notified: {productName} is available.");
    }
}
