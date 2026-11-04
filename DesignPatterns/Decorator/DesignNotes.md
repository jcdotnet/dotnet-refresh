# Decorator Pattern — Design Notes

## Principle Overview

The Decorator pattern allows additional responsibilities to be added to an object dynamically by wrapping it with other objects.

Decorators implement the same interface as the object they wrap, allowing them to be combined without modifying the original implementation.

## Exercise 1 — Notification System

### Initial Design

The notification system consisted of three independent classes:

- `NotificationService`: sends notifications.
- `NotificationLogger`: logs notification messages.
- `EncryptedNotificationService`: encrypts messages using a simple Caesar cipher.

The client (`Program.cs`) was responsible for instantiating these classes and coordinating the workflow.

### Identified Design Problem

The client was responsible for coordinating all additional operations.

Adding more functionalities increased the complexity of the client code and made it harder to combine and reuse those functionalities independently.

The original notification service also had no mechanism for extending its behavior dynamically.

### Refactoring Goal

The original implementation was refactored using the Decorator pattern.

An `INotificationService` interface was introduced to define a common contract for sending notifications.

`NotificationService` implements this interface and provides the original notification functionality.

An abstract `NotificationDecorator` was introduced to wrap an `INotificationService` object while implementing the same interface.

Two concrete decorators were created:

- `LoggingNotificationDecorator`: logs the message before delegating the operation.
- `EncryptionNotificationDecorator`: encrypts the message before delegating the operation.

As a result, additional functionalities can be combined dynamically by wrapping the original notification service with different decorators, without modifying its implementation.

## Additional Concepts — Wrapping

Wrapping means that a decorator receives another object through its constructor and keeps a reference to it.

The decorator implements the same interface as the wrapped object, allowing decorators to be nested.

Each decorator can add behavior before or after delegating the operation to the wrapped object.

This allows multiple decorators to be combined dynamically without modifying the original service.

## Additional Concepts — Decorator, DIP and DI

These concepts are related but solve different problems.

- **Decorator:** A design pattern that adds responsibilities to an object dynamically through wrapping.
- **DIP (Dependency Inversion Principle):** A SOLID principle that encourages high-level modules to depend on abstractions rather than concrete implementations.
- **DI (Dependency Injection):** A technique for providing dependencies to a class from the outside, commonly through constructor injection.

### How They Work Together

In this exercise:

- `NotificationDecorator` depends on the `INotificationService` abstraction (DIP).
- The wrapped notification service is provided through the constructor (DI).
- Concrete decorators add additional functionality while preserving the same interface (Decorator).

**Key takeaway:** Decorator adds behavior through wrapping, DIP guides dependency relationships, and DI provides the mechanism to supply dependencies.