# Dependency Inversion Principle (DIP)

## Principle Overview

High-level modules should not depend on low-level modules. Both should depend on abstractions.

Abstractions should not depend on details. Details should depend on abstractions.

This means that high-level business logic should depend on interfaces or abstractions rather than concrete implementations.

# Exercise 1 — Notification System

## Initial Design

The initial implementation defines two classes:

- `EmailSender`: responsible for sending messages.
- `NotificationService`: responsible for coordinating the notification process.

`NotificationService` receives an `EmailSender` instance through its constructor and directly depends on this concrete implementation.

## Identified Design Problem

The `NotificationService` class is tightly coupled to the concrete `EmailSender` implementation.

For example:

- **Concrete dependency:** `NotificationService` depends directly on `EmailSender` instead of an abstraction.
- **Extensibility:** If we want to introduce another notification mechanism, such as SMS, we would need to modify `NotificationService`.
- **Maintainability:** This coupling makes the system less flexible and makes it harder to introduce new implementations without changing existing code.

## Refactoring Goal

Apply the Dependency Inversion Principle (DIP) by introducing an abstraction for sending messages so that high-level modules depend on abstractions rather than concrete implementations.

This should allow different notification mechanisms to be introduced without modifying the existing `NotificationService` class.