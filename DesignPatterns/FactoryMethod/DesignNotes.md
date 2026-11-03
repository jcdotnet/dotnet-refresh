# Factory Method Pattern — Design Notes

## Principle Overview

The Factory Method pattern defines an interface for creating objects but allows subclasses to decide which concrete class to instantiate.

It delegates object creation to specialized factory implementations, separating the creation process from the code that uses the created objects.

## Exercise 1 — Notification System

### Initial Design

The `NotificationService` class was responsible for creating and sending different types of notifications:

- `EmailNotification`
- `SmsNotification`
- `PushNotification`

It used a switch statement to select and instantiate the appropriate notification class.

### Identified Design Problem

The `NotificationService` class was tightly coupled to concrete notification implementations.

It was responsible for both object creation and notification processing.

Adding a new notification type required modifying the existing `SendNotification()` method, making the class harder to extend and maintain.

### Refactoring Goal

The original implementation was refactored using the Factory Method pattern.

An `INotification` interface was introduced to define a common contract for notification processing.

An abstract `NotificationFactory` class was created with a `Create()` factory method.

Each concrete factory implements this method and creates its corresponding notification:

- `EmailNotificationFactory`
- `SmsNotificationFactory`
- `PushNotificationFactory`

`NotificationService` was refactored to receive a `NotificationFactory` through its constructor and delegate object creation to it.

As a result, notification creation is separated from notification processing, and new notification types can be introduced without modifying `NotificationService`.

## Additional Concepts — Factory Method, DIP and DI

These concepts are related but solve different problems.

- **Factory Method:** A design pattern that delegates object creation to specialized factory implementations.
- **DIP (Dependency Inversion Principle):** A SOLID principle that encourages high-level modules to depend on abstractions rather than concrete implementations.
- **DI (Dependency Injection):** A technique for providing dependencies to a class from the outside, commonly through constructor injection.

### How They Work Together

In this exercise:

- `NotificationService` depends on the abstract `NotificationFactory` (DIP).
- The concrete factory is provided through constructor injection (DI).
- Concrete factories decide which notification object to instantiate (Factory Method).

## Comparison: Strategy vs Factory Method

Both patterns can use abstractions, constructor injection and Dependency Injection to reduce coupling.

| Strategy | Factory Method |
|---|---|
| `IPaymentStrategy` | `NotificationFactory` |
| `CreditCardPayment` | `EmailNotificationFactory` |
| `PaymentProcessor` | `NotificationService` |
| Encapsulates interchangeable behaviors. | Delegates object creation to specialized factory methods. |

**Fundamental difference:**

- Strategy encapsulates interchangeable algorithms or behaviors.
- Factory Method delegates object creation to specialized factory methods, allowing concrete factories to decide which object to instantiate.

**Important:** Dependency Injection is a technique that can be used with both patterns, but it is not what defines either pattern.