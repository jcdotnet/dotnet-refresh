namespace OCP.Original;

public static class DiscountCalculator
{
    public static decimal ApplyDiscount(Customer customer, decimal originalPrice)
    {
        if (customer is PremiumCustomer)
        {
            return originalPrice * 0.90m; // 10% discount
        }

        return originalPrice * 0.95m; // 5% discount

    }
}
