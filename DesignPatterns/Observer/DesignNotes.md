# Observer Pattern

## Principle Overview

The Observer pattern defines a one-to-many dependency between objects. When the state of one object changes, all its subscribed observers are notified automatically.

It allows an object (the Subject) to notify interested objects (the Observers) without needing to know their concrete implementations.

## Exercise

**Product Notifications**

The exercise simulated a product availability notification system.

Users could subscribe to a product and receive a notification when it became available.

The goal was to decouple the product availability logic from the notification recipients.

## Initial Design

The initial implementation contained:

- `Product`, representing a product and its availability.
- `User`, representing a user who could receive notifications.
- `Program.cs`, responsible for manually notifying each user.

The client had to know every user and call `ReceiveNotification()` individually.

## Identified Design Problem

The notification logic was tightly coupled to the client.

Adding or removing users required modifying the code responsible for sending notifications.

This made the solution harder to maintain and prevented the product availability logic from being independent of its notification recipients.

## Refactoring Goal

Apply the Observer pattern to decouple the product from its notification recipients.

The refactored implementation introduced:

- `IObserver`, defining the `Update()` method that observers must implement.
- `ISubject`, defining the methods to subscribe, unsubscribe and notify observers.
- `User`, implementing `IObserver` and receiving product availability notifications.
- `Product`, implementing `ISubject` and maintaining a collection of subscribed observers.

The `Product` class notifies its observers when its availability changes to `true`.

The notification is triggered directly from the `IsAvailable` property setter, so the client does not need to call `Notify()` manually.

The implementation also avoids unnecessary notifications when the assigned availability value is the same as the current value.

## Additional Concepts

### Subject and Observer Responsibilities

The Subject is responsible for maintaining its observers and notifying them when relevant changes occur.

Observers are responsible for reacting to those notifications.

The Subject depends on the observer abstraction (`IObserver`), not on concrete observer implementations such as `User`.

### Loose Coupling

The Product class does not need to know which users are subscribed or how they handle notifications.

New observer implementations can be introduced without modifying the Product class.


### Observer in Modern Frameworks

**.NET**

C# provides a built-in event mechanism that can also be used to implement the Observer pattern.

In this exercise, the pattern was implemented explicitly using interfaces and a collection of observers to understand its underlying structure.

**Angular / RxJS**

RxJS uses the Observer pattern through `Observable`, `Observer` and `Subject`.

- An `Observable` represents a stream of values over time.
- An `Observer` subscribes to the stream and reacts to emitted values.
- A `Subject` acts both as an Observable and as an Observer, allowing values to be emitted to multiple subscribers.

Angular uses RxJS extensively for asynchronous operations, HTTP requests and reactive data flows.

**React**

React supports subscription-based integrations through mechanisms such as `useSyncExternalStore`, which allows components to subscribe to external stores and re-render when their data changes.

This is closely related to the Observer pattern, although React's component model is not itself a direct implementation of the GoF pattern.