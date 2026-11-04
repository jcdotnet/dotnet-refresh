namespace Adapter.Refactored.Interfaces;

public interface IPaymentGateway
{
    public void ProcessPayment(decimal amount);
}
