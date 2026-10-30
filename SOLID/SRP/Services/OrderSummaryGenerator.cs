using SRP.Models;

namespace SRP.Services;

public static class OrderSummaryGenerator
{

    /// <summary>
    /// Generates an order summary
    /// </summary>
    /// <param name="order">The order to generate the summary for.
    /// Passing the order as a param instead of creating a private field because the instance 
    /// does not need to keep the order and can generate different summaries from different orders
    /// </param>
    /// <returns>The order summary</returns>
    public static string Generate(Order order)
    {
        return $"""

        Product Name:   {order.ProductName} 
        Quantity:       {order.Quantity}

        Total Price:    {order.TotalPrice}
        """;
    }
}
