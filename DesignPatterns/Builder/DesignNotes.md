# Builder Pattern

## Principle Overview

The Builder pattern separates the construction of a complex object from its representation.

It allows an object to be constructed step by step, providing a flexible way to configure its properties without exposing the construction process to the client.

It is particularly useful when objects have multiple configuration options or complex construction requirements.

## Exercise

**Computer Configuration**

The exercise simulated a computer configuration system.

A Computer object contained several configurable components:

- CPU
- RAM
- Storage
- GPU

The goal was to separate the construction process from the final Computer object and allow different configurations to be created through a fluent interface.

## Initial Design

The initial implementation used object initializers to create and configure Computer instances.

This approach was simple and suitable for the exercise's initial requirements.

However, as the number of configuration options and construction requirements grows, object initialization can become harder to manage.

The client was responsible for knowing which properties needed to be configured and how to initialize the object.

## Identified Design Problem

Object creation and configuration were handled directly by the client.

For more complex objects, this could lead to duplicated construction logic and make it harder to manage different configuration requirements.

## Refactoring Goal

Apply the Builder pattern to separate the construction process from the final Computer object.

The refactored implementation introduced:

- `ComputerBuilder`, responsible for constructing Computer instances.
- Configuration methods (`SetCPU`, `SetRAM`, `SetStorage` and `SetGPU`) that configure the object and return the current builder instance.
- `Build()`, which returns the constructed Computer object.

The builder uses method chaining to allow multiple configuration methods to be called in sequence.

The `Computer` class remains independent of `ComputerBuilder`.

## Additional Concepts

### Fluent Interface

The configuration methods return the current builder instance (`this`), allowing method chaining.

This creates a readable API that expresses the construction process as a sequence of configuration steps.

### Real-World Applications

**.NET**

- `StringBuilder` provides a fluent API for progressively constructing strings.
- `IServiceCollection` supports chained service registration when configuring dependency injection.
- `WebApplication.CreateBuilder()` starts the configuration process for an ASP.NET Core application.

These APIs use builder-style construction, although their internal implementations do not necessarily correspond exactly to the GoF Builder pattern.

**JavaScript / TypeScript**

Builder-style APIs can be used to construct complex configuration objects, HTTP requests or application settings through chained methods.

**React / Angular**

The Builder pattern is not a central framework feature, but the approach can be useful when constructing complex configuration objects, component options or request payloads before passing them to components or services.