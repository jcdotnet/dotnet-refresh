using Strategy.Refactored.Interfaces;

namespace Strategy.Refactored;

public class CreditCardPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount}€ by credit card");
    }
}
