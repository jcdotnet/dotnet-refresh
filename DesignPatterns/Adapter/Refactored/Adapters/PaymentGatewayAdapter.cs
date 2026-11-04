using Adapter.Original;
using Adapter.Refactored.Interfaces;

namespace Adapter.Refactored.Adapters;

public class PaymentGatewayAdapter(ExternalPaymentGateway externalPaymentGateway) : IPaymentGateway
{
    public void ProcessPayment(decimal amount)
    {
        externalPaymentGateway.MakePayment(amount.ToString());
        Console.WriteLine("Payment processed by the app");
    }
}
