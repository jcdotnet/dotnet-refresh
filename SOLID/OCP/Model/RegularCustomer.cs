namespace OCP.Model;

public class RegularCustomer : Customer
{
    public override decimal GetDiscountPercentage()
    {
        return 0.05m;
    }
}
