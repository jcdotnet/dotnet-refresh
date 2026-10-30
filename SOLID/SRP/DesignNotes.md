# Exercise 1 — Order Processing

## Initial Design

The initial implementation places several responsibilities inside the `Order` class:

- Representing order information.
- Calculating the order total.
- Generating the order summary.
- Saving the order to a file.
- Handling console output when the order is invalid.

## Identified Design Problem

The `Order` class has multiple reasons to change because it handles several different responsibilities.

For example:

- **Business logic:** If the rules for calculating the order total change (for example, introducing discounts or taxes), we need to modify the order logic (the `Order` class).
- **Summary generation:** If we want to change the order summary format (for example, adding new information, changing labels or generating a different output format), we need to modify the `Order` class because it contains the `GenerateOrder()` method.
- **Persistence:** If we decide to store orders in a database instead of a text file, we need to modify the `Order` class because it contains the `Save()` method.
- **User feedback:** If we change how invalid orders are reported (for example, replacing console messages with exceptions or another notification mechanism), we also need to modify the `Order` class.

These changes are unrelated to each other, but they all affect the same class.

This makes the `Order` class responsible for too many things and gives it multiple reasons to change.

## Refactoring Goal

Apply the Single Responsibility Principle (SRP) by separating responsibilities while preserving the application's expected behavior.