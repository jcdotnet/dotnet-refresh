# Interface Segregation Principle (ISP)

## Principle Overview

Clients should not be forced to depend on interfaces they do not use.

This means that interfaces should be small, specific and focused on the behaviors required by their consumers.

# Exercise 1 — Worker System

## Initial Design

The initial implementation defines a single `IWorker` interface containing two methods:

- `Work()`: represents the ability to work.
- `Eat()`: represents the ability to eat.

Both `HumanWorker` and `RobotWorker` implement this interface.

## Identified Design Problem

The `IWorker` interface forces every implementing class to provide implementations for all its methods, even when some behaviors are not relevant.

For example:

- **Unnecessary methods:** `RobotWorker` must implement `Eat()` even though it does not need this behavior.
- **Unnecessary dependencies:** Classes are forced to depend on methods they do not use.
- **Maintainability:** As new worker types and behaviors are introduced, a large interface can become increasingly difficult to maintain.

## Refactoring Goal

Apply the Interface Segregation Principle (ISP) by splitting the original interface into smaller, more specific interfaces so that each class only implements the behaviors it actually needs.