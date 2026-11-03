using Strategy.Refactored.Interfaces;

namespace Strategy.Refactored;

public class BankTransferPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount}€ by bank transfer");
    }
}
