namespace Adapter.Original;

public class ExternalPaymentGateway
{
    public void MakePayment(string amount)
    {
        Console.WriteLine($"Payment processed by the external gateway: {amount}");
    }
}
