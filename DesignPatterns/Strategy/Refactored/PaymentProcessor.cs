using Strategy.Refactored.Interfaces;

namespace Strategy.Refactored;

// DI is used to provide a payment stragety to this class
public class PaymentProcessor(IPaymentStrategy paymentStrategy)
{
    public void ProcessPayment(decimal amount)
    {
        paymentStrategy.Pay(amount);
    }
}
