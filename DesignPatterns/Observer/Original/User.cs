namespace Observer.Original;

public class User
{
    public required string Name { get; set; }
    public void ReceiveNotification(string productName)
    {
        Console.WriteLine($"{Name} was notified: {productName} is available");
    }
}
