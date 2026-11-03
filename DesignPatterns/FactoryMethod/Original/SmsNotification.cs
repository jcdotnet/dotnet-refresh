namespace FactoryMethod.Original;

public class SmsNotification
{
    public void Send(string message)
    {
        Console.WriteLine("SMS sent!");
    }
}
