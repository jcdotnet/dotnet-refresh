using Strategy.Refactored.Interfaces;

namespace Strategy.Refactored;

public class PaypalPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount}€ by PayPal");
    }
}
