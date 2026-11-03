# Strategy Pattern — Design Notes

## Principle Overview

The Strategy pattern defines a family of interchangeable algorithms, encapsulates each one in a separate class, and makes them interchangeable through a common interface.

It allows the behavior to be selected and changed without modifying the class that uses it.

## Exercise 1 — Payment Processing System

### Initial Design

The `PaymentProcessor` class was responsible for processing all payment methods:

- CreditCard
- PayPal
- BankTransfer

It used a switch statement to select the appropriate payment processing logic.

### Identified Design Problem

The `PaymentProcessor` class contained the implementation details of every payment method.

Adding a new payment method required modifying the existing class and introducing another conditional branch.

As the number of payment methods increased, the class became harder to maintain and extend.

### Refactoring Goal

An `IPaymentStrategy` interface was introduced to define a common contract for payment processing.

Each payment method was encapsulated in its own implementation:

- `CreditCardPayment`
- `PayPalPayment`
- `BankTransferPayment`

`PaymentProcessor` was refactored to depend on the `IPaymentStrategy` abstraction and delegate payment processing to the selected strategy.

As a result, new payment methods can be introduced without modifying `PaymentProcessor`.

## Additional Concepts — Strategy, DIP and DI

These concepts are related but solve different problems.

- **Strategy:** A design pattern that encapsulates interchangeable behaviors behind a common abstraction.
- **DIP (Dependency Inversion Principle):** A SOLID principle that encourages high-level modules to depend on abstractions rather than concrete implementations.
- **DI (Dependency Injection):** A technique for providing dependencies to a class from the outside, commonly through constructor injection. It is frequently used when applying principles such as DIP and patterns such as Strategy.

### How They Work Together

In this exercise:

- `PaymentProcessor` depends on the `IPaymentStrategy` abstraction (DIP).
- The concrete payment strategy is provided through the constructor (DI).
- Different payment implementations can be exchanged without modifying `PaymentProcessor` (Strategy).

**Key takeaway:** Strategy defines interchangeable behaviors, DIP guides dependency relationships, and DI provides the mechanism to supply dependencies.