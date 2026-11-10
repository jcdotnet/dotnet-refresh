
# Refactoring

## What is Refactoring?

Refactoring is the process of restructuring existing code without changing its observable behavior.

Its purpose is to improve code readability, maintainability and internal design without modifying what the application does.

## Refactoring Techniques

Refactoring techniques are transformations applied to existing code to improve its structure while preserving its behavior.

### Extract Method

Extract Method consists of moving a block of code that performs a specific task into a separate method with a descriptive name. This helps separate responsibilities and makes the original method easier to understand.

**Purpose:**
- Break down long methods into smaller, focused methods.
- Give meaningful names to specific operations.
- Improve readability and reduce complexity.
- Make individual operations easier to understand and maintain.

**When to use it:**
- A method contains several distinct operations.
- A block of code performs a clearly identifiable task.
- The same block of code is repeated in multiple places.

**Example:**

Before:

```csharp
public void SendNotification()
{
    // Validation logic
    // Notification preparation
    // Notification sending
}
```

After:

```csharp
public void SendNotification()
{
    ValidateNotification();
    PrepareNotification();
    Send();
}
```

Extract Method moves a block of code into a separate method with a descriptive name. This makes the original method easier to understand by hiding implementation details behind meaningful method names.

---

## Code Smells

Code Smells are characteristics of source code that may indicate problems in its design or structure.

They do not necessarily mean that the code is incorrect, but they can indicate that its maintainability, readability or extensibility could be improved.

Identifying Code Smells helps determine when refactoring may be beneficial.
