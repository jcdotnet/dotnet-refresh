

# Open/Closed Principle (OCP)

Software entities (classes, modules, functions, etc.) should be open for extension but closed for modification.

This means that we should be able to introduce new functionality without modifying existing, working code.

# Exercise 1 — Customer Discount System

## Initial Design

The initial implementation places the discount calculation logic inside the `DiscountCalculator` class.

- `Customer` represents the base customer type.
- `RegularCustomer` and `PremiumCustomer` represent specific customer types.
- `DiscountCalculator` determines the discount based on the customer's concrete type and calculates the final price.

## Identified Design Problem

The `DiscountCalculator` class needs to know about each customer type to determine the corresponding discount.

For example:

- **Adding new customer types:** If we introduce another customer type with a different discount, we need to modify the `DiscountCalculator` class.
- **Growing conditional logic:** As more customer types are introduced, the conditional logic inside `ApplyDiscount()` will grow.
- **Maintenance:** Changes to discount rules for new customer types will require modifying the same class, increasing its complexity and the risk of introducing bugs.

## Refactoring Goal

Apply the Open/Closed Principle (OCP) by refactoring the discount calculation system so that new customer types with different discount rules can be introduced without modifying the existing `DiscountCalculator` class or its existing implementation.