namespace Strategy.Original;

public class PaymentProcessor
{
    public void ProcessPayment(PaymentMethod method, decimal amount)
    {
        switch (method)
        {
            case PaymentMethod.CreditCard:
                Console.WriteLine($"Paid {amount}€ by credit card");
                break;
            case PaymentMethod.PayPal:
                Console.WriteLine($"Paid {amount}€ by PayPal");
                break;
            case PaymentMethod.BankTransfer:
                Console.WriteLine($"Paid {amount}€ by bank transfer");
                break;
            default:
                break;
        }
    }
}
