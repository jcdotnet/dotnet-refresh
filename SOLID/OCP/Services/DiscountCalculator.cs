using OCP.Model;

namespace OCP.Services;

public static class DiscountCalculator
{
    public static decimal ApplyDiscount(Customer customer, decimal originalPrice)
    {
        // if (customer is PremiumCustomer)
        // OCP: No type checking is needed because each customer provides its percentage

        return originalPrice * (1 - customer.GetDiscountPercentage());
    }
}
