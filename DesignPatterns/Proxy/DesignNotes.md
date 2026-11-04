# Proxy Pattern

## Principle Overview

The Proxy pattern provides a substitute or placeholder for another object to control access to it.

The Proxy implements the same interface as the real object and forwards requests to it, potentially performing additional operations before or after delegation.

It allows access control and other responsibilities to be handled without modifying the real object's implementation.

## Exercise

**Protected Document Access**

The exercise simulated a document management system containing public and confidential documents.

The goal was to introduce access control without modifying the original document implementation.

## Initial Design

The initial implementation allowed clients to access `Document` instances directly.

The `Display()` method exposed the document content without performing any authorization checks.

Consequently, any client with a reference to a document could display its content.

## Identified Design Problem

The document had no mechanism to control access to its content.

Adding authorization logic directly to `Document` would mix document responsibilities with access control.

## Refactoring Goal

Apply the Proxy pattern to control access to documents without modifying the real document implementation.

The refactored implementation introduced:

- `IDocument`, defining the common interface.
- `Document`, implementing the real document functionality.
- `DocumentProxy`, implementing the same interface and receiving a `Document` through its constructor.

The proxy exposes an `IsAuthorized` property and checks authorization before delegating the `Display()` operation to the real document.

When access is denied, the proxy displays an access denied message instead of forwarding the request.

## Additional Concepts

### Real Subject and Proxy

The real subject (`Document`) contains the actual document functionality.

The proxy (`DocumentProxy`) implements the same interface and controls access to the real subject.

The client can interact with either implementation through `IDocument`.

### Access Control and Encapsulation

The Proxy pattern can be used to introduce access control without modifying the real object's implementation.

However, the proxy only controls access through itself. It does not prevent clients from accessing the real object directly if they already have a reference to it.

In a real application, the creation and distribution of document references should be designed so that clients interact through the proxy rather than accessing the real document directly.

### Real-World Applications

**.NET**

- Entity Framework Core uses proxy objects for features such as lazy loading.
- Remote proxies can represent objects that exist outside the current process.
- Proxies can be used to introduce caching, logging or authorization around existing services.

**JavaScript / TypeScript**

JavaScript provides a native `Proxy` object that allows developers to intercept and customize operations performed on another object.

It can be used for validation, access control, property observation and other object interaction mechanisms.

**Angular / React**

The Proxy pattern is not a central feature of either framework, but JavaScript proxies can be used in state management, validation and integration layers.

In Angular, HTTP interceptors provide a related interception approach, although they are not themselves an implementation of the GoF Proxy pattern.