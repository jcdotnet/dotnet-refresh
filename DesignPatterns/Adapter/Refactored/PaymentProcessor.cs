using Adapter.Refactored.Interfaces;

namespace Adapter.Refactored;

public class PaymentProcessor(IPaymentGateway paymentGateway)
{
    public void ProcessPayment (decimal amount)
    {
        paymentGateway.ProcessPayment(amount);
    }
}
