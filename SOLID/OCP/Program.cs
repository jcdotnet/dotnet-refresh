// OPEN/CLOSED PRINCIPLE (OCP)
//
// EXERCISE 1 — Original Implementation
//
// Implement a customer discount system.
//
// REQUIREMENTS:
//
// 1. Create a Customer base class.
//    - Include an Id and a Name.
//
// 2. Create two customer types:
//    - RegularCustomer
//    - PremiumCustomer
//
// 3. Create a DiscountCalculator class.
//    - Implement a method that receives a customer and an original price.
//    - Regular customers receive a 5% discount.
//    - Premium customers receive a 10% discount.
//    - The method must return the final price after applying the discount.
//
// 4. In Program.cs:
//    - Create one regular customer and one premium customer.
//    - Calculate and display their final prices.
//
// IMPORTANT:
//
// - Implement the requirements as described.
// - Do not apply OCP yet.
// - Do not introduce interfaces or additional abstractions.
// - Keep the implementation simple.
//
// YOUR IMPLEMENTATION:
{
    var regularCustomer = new OCP.Original.RegularCustomer() { Id = 1, Name = "John Doe" };
    var premiumCustomer = new OCP.Original.PremiumCustomer() { Id = 2, Name = "Jane Doe" };
    Console.WriteLine(OCP.Original.DiscountCalculator.ApplyDiscount(regularCustomer, 100));
    Console.WriteLine(OCP.Original.DiscountCalculator.ApplyDiscount(premiumCustomer, 100));
}

// IDENTIFY
//
// 1. What happens if we introduce a new customer type with a different discount?
// 2. Which class would need to be modified?
// 3. What problems could this cause as the system grows?

// JC Analysis
//
// We would have to modify the DiscountCalculator class to update the ApplyDiscount method,
// This could lead to maintenance issues as the code grows because the method will become complex.

// AI REVIEW:
//
// Your analysis is correct.
//
// - Adding a new customer type with a different discount would require modifying DiscountCalculator.
// - The class needs to know about each customer type and its corresponding discount.
// - As new customer types are introduced, the conditional logic will grow.
// - This makes the class harder to maintain and increases the risk of introducing bugs.

// DESIGN — REFACTORED IMPLEMENTATION
//
// TODO:
// 1. Add a method to Customer that returns its discount percentage.
// 2. Override that method in RegularCustomer and PremiumCustomer.
// 3. Modify DiscountCalculator to calculate the final price
//    using the discount provided by the customer.
// 4. Remove the conditional logic that checks the customer type.
//
// YOUR IMPLEMENTATION:
{
    var regularCustomer = new OCP.Model.RegularCustomer() { Id = 1, Name = "John Doe" };
    var premiumCustomer = new OCP.Model.PremiumCustomer() { Id = 2, Name = "Jane Doe" };
    Console.WriteLine(OCP.Services.DiscountCalculator.ApplyDiscount(regularCustomer, 100));
    Console.WriteLine(OCP.Services.DiscountCalculator.ApplyDiscount(premiumCustomer, 100));
}

// Open for extension: We can add new customer types with different discounts.
// Closed for modification: We don't need to modify DiscountCalculator to support them.

// IMPORTANT:
// 
// OCP does not mean that a class can never be modified.
// It means that new functionality should be added through extension
// rather than by modifying existing code that already works.
// 
// A well-designed class should provide extension points that allow
// new behavior without requiring changes to its existing implementation.