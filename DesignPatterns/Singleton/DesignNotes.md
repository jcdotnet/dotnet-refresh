# Singleton Pattern

## Principle Overview

The Singleton pattern ensures that a class has only one instance and provides a global access point to that instance.

It is useful when an application needs a single shared object to coordinate or manage a resource.

## Exercise

**Application Configuration**

The exercise focused on an application configuration object that should be shared across different parts of the application.

The goal was to ensure that all parts of the application access the same configuration instance and therefore share the same configuration state.

## Initial Design

The initial implementation allowed external code to create multiple instances of `ApplicationConfiguration`.

Each instance maintained its own `ApplicationName` value.

As a result, different parts of the application could hold different configuration values, potentially leading to inconsistent application settings.

## Identified Design Problem

The application needed a single shared configuration instance.

Allowing multiple instances meant that changes made to one instance would not be reflected in other instances.

This could cause inconsistent behavior when different parts of the application relied on their own configuration objects.

## Refactoring Goal

Implement the Singleton pattern to ensure that `ApplicationConfiguration` has only one instance.

The refactored implementation introduced:

- A private static readonly field named `_instance`, initialized with a new `ApplicationConfiguration`.
- A private constructor to prevent external instantiation.
- A public static read-only property named `Instance` to provide access to the shared instance.

The `ApplicationName` property belongs to the shared instance, so all references to `ApplicationConfiguration.Instance` access the same configuration state.

The implementation uses eager initialization, meaning the instance is created when the static field is initialized.

## Additional Concepts

### Eager Initialization

The Singleton instance is created during static field initialization, rather than waiting until the first request for the instance.

This is the approach used in this exercise.

### Reference Equality

`ReferenceEquals()` was used to verify that two variables obtained through `ApplicationConfiguration.Instance` point to exactly the same object.

This confirms that the application is accessing a shared instance rather than separate objects with potentially equal values.

### Singleton Scope

The Singleton guarantees one instance within the application process. It does not guarantee a single instance across multiple processes.