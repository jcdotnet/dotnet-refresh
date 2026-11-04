# Adapter Pattern

## Principle Overview

The Adapter pattern allows incompatible interfaces to work together.

It acts as a bridge between an existing class and the interface expected by the application. The adapter wraps the external component and translates the calls or data between the two interfaces.

This allows the application to use external components without modifying their original APIs.

## Exercise

**Payment Gateway Integration**

The application had its own `PaymentProcessor`, which expected a payment amount as a `decimal`.

An external payment provider, `ExternalPaymentGateway`, exposed a different API: its `MakePayment()` method expected the amount as a `string`.

The goal was to integrate the external provider without modifying its existing implementation.

## Initial Design

The application contained two independent components:

- `PaymentProcessor`, which exposed `ProcessPayment(decimal amount)`.
- `ExternalPaymentGateway`, which exposed `MakePayment(string amount)`.

Their interfaces were incompatible. The application could not use the external provider directly through its existing payment processing contract.

## Identified Design Problem

The main problem was the incompatibility between the application's expected interface and the external provider's API.

The application would need to know the external provider's implementation details to use it directly.

Integrating additional providers with different APIs could introduce more conditional logic and increase coupling, making the payment processing code harder to maintain.

## Refactoring Goal

Introduce an adapter that makes the external provider compatible with the application's expected interface.

The refactored design introduced:

- `IPaymentGateway`, defining the interface expected by the application.
- `PaymentGatewayAdapter`, implementing that interface and wrapping `ExternalPaymentGateway`.
- `PaymentProcessor`, depending on `IPaymentGateway` instead of a concrete provider.

The adapter converts the `decimal` amount into a `string` and delegates the payment operation to the external provider.

The external provider remains unchanged.

## Additional Concepts

### Adapter and Dependency Inversion Principle (DIP)

The `PaymentProcessor` depends on the abstraction `IPaymentGateway`, rather than directly depending on the external provider.

The adapter implements that abstraction and handles the integration details.

This reduces coupling between the application's payment processing logic and the external provider.

### Adapter and Dependency Injection (DI)

The adapter is provided to `PaymentProcessor` through constructor injection.

In this exercise, the dependencies were instantiated and connected manually in `Program.cs`. No DI container was used.

### Real-World Application in .NET

A similar approach can be used when integrating an external logging library into a .NET application.

For example, an application may depend on the `ILogger` abstraction while an adapter translates those calls into the API expected by a third-party logging library.

This allows the application to use the external library without depending directly on its specific API.