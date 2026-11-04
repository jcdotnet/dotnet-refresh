# Prototype Pattern

## Principle Overview

The Prototype pattern is a creational design pattern that allows creating new objects by cloning existing instances instead of constructing them from scratch.

It is useful when object creation involves repeated configuration or when creating objects with similar initial states.

The pattern defines a cloning mechanism that allows an object to create copies of itself.

## Exercise

The exercise consisted of implementing a Game Character system.

Each character has the following properties:

- Name
- Health
- Strength
- Weapon

The objective was to avoid manually initializing every property when creating characters with similar configurations.

## Initial Design

In the original implementation, each character was created independently using `new GameCharacter()`, requiring all properties to be initialized manually.

```csharp
var warrior = new GameCharacter()
{
    Name = "Warrior",
    Health = 100,
    Strength = 80,
    Weapon = "Sword"
};

var eliteWarrior = new GameCharacter()
{
    Name = "Elite Warrior",
    Health = 70,
    Strength = 100,
    Weapon = "Sword"
};
```

Although both characters share some configuration values, creating a new character requires repeating all property assignments.

This results in duplicated initialization logic and makes it harder to maintain configurations when new properties are introduced.

## Identified Design Problem

The initial implementation presented the following problems:

- **Code Duplication:** Every character required manual property initialization.
- **Repeated Configuration:** Similar objects required repeating configuration values.
- **Maintainability:** Adding new properties could require updating multiple object initializations.
- **No Cloning Mechanism:** There was no mechanism to create a new character from an existing instance.

## Refactoring Goal

The Prototype pattern was implemented to allow creating new characters by cloning existing instances.

The refactored implementation introduced the following structure:

### IPrototype<T>

A generic interface defining the cloning contract:

```csharp
public interface IPrototype<T>
{
    T Clone();
}
```

### GameCharacter

The `GameCharacter` class implements `IPrototype<GameCharacter>` and provides the `Clone()` method.

```csharp
public GameCharacter Clone()
{
    return new GameCharacter
    {
        Name = Name,
        Health = Health,
        Strength = Strength,
        Weapon = Weapon
    };
}
```

The cloning method creates a new instance and copies the property values from the original character.

### Cloning and Object Independence

The cloned character has the same initial property values as the original, but it is a different object.

Modifying the clone does not modify the original character.

`ReferenceEquals()` can be used to verify that both variables reference different instances.

## Additional Concepts

### Shallow Copy vs Deep Copy

A shallow copy creates a new object and copies its field values. Reference-type fields continue pointing to the same referenced objects.

A deep copy also duplicates referenced objects, ensuring that the copied object has independent nested objects.

The implementation in this exercise explicitly creates a new `GameCharacter` and copies its properties. Since the current properties are value types or immutable strings, this is sufficient to achieve independence for this example.

### ICloneable and MemberwiseClone()

.NET provides the `ICloneable` interface, which defines a `Clone()` method returning `object`.

`MemberwiseClone()` is a protected method inherited from `System.Object` that creates a shallow copy of an object.

However, `ICloneable` does not specify whether cloning should produce a shallow or deep copy.

The exercise uses a custom generic `IPrototype<T>` interface instead, providing a strongly typed cloning contract.

### Prototype in Real Applications

Prototype can be useful when:

- Creating objects from predefined configurations.
- Duplicating complex objects with an existing initial state.
- Creating multiple instances based on templates.
- Avoiding repeated initialization logic.

In .NET applications, cloning can also be implemented through custom copy constructors or dedicated cloning methods, depending on the requirements.