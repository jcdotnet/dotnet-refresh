
namespace OCP.Model;

public class PremiumCustomer : Customer
{
    public override decimal GetDiscountPercentage()
    {
        return 0.1m;
    }
}
