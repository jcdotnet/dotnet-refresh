# Liskov Substitution Principle (LSP)

## Principle Overview

Subtypes must be substitutable for their base types without altering the correctness of the program.

## Exercise 1 — Rectangle and Square

## Initial Design

The initial implementation defines a `Rectangle` class with independent `Width` and `Height` properties and a `GetArea()` method.

A `Square` class inherits from `Rectangle`, assuming that a square can be represented as a specialized rectangle.

## Identified Design Problem

The inheritance relationship introduces a behavioral incompatibility:

- **Rectangle behavior:** A rectangle allows its `Width` and `Height` to be modified independently.
- **Square constraints:** A square must always have equal sides.
- **Substitution:** A `Square` cannot preserve the expected behavior of a `Rectangle` when its dimensions are modified independently.

This means that using a `Square` wherever a `Rectangle` is expected can lead to unexpected behavior.

## Refactoring Goal

Apply the Liskov Substitution Principle (LSP) by introducing a common abstraction (`Shape`) that allows `Rectangle` and `Square` to be used interchangeably through their shared behavior without violating their individual properties.