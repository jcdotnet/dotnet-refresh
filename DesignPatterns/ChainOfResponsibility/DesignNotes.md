# Chain of Responsibility Pattern

## Principle Overview

The Chain of Responsibility pattern allows a request to be passed along a chain of handlers.

Each handler is responsible for processing a specific part of the request. A handler can process the request, reject it or pass it to the next handler in the chain.

This pattern decouples the sender of a request from the objects responsible for processing it.

## Exercise

**Request Processing System**

The exercise simulated a request processing system where each request had to pass three checks:

- Authentication
- Validation
- Authorization

The goal was to separate each processing step and allow them to be executed sequentially without centralizing all the logic in the client.

## Initial Design

The initial implementation contained:

- `Request`, representing the request and its authentication, validation and authorization states.
- `Program.cs`, responsible for checking all conditions and deciding whether each request was approved or rejected.

A helper method named `PrintRequestStatus()` was introduced to avoid duplicating the validation logic.

However, all processing decisions remained centralized in the client.

## Identified Design Problem

The client was responsible for knowing and coordinating every processing step.

As the number of processing steps grows, the centralized logic can become more complex and difficult to maintain.

Adding or modifying processing steps would require changes to the centralized processing logic.

## Refactoring Goal

Apply the Chain of Responsibility pattern to separate each processing step into an independent handler.

The refactored implementation introduced:

- `RequestHandler`, an abstract base class responsible for maintaining the reference to the next handler and delegating requests.
- `AuthenticationHandler`, responsible for checking authentication.
- `ValidationHandler`, responsible for checking request validity.
- `AuthorizationHandler`, responsible for checking authorization.
- `Request`, containing the information required by the handlers.

Each concrete handler performs its own check.

If the check fails, the request is rejected and processing stops. If it succeeds, the request is passed to the next handler.

The chain is configured in `Program.cs` using `SetNext()`, and requests are submitted to the first handler.

## Additional Concepts

### Handler Responsibilities

Each handler has a single processing responsibility.

This makes individual processing steps easier to understand, maintain and extend.

### Method Chaining

The `SetNext()` method returns the next handler, allowing the chain to be configured through method chaining.

For example, authentication, validation and authorization handlers can be connected in a readable sequence.

### Loose Coupling

The client does not need to know how each handler processes the request.

It only needs to know the first handler in the chain.

New handlers can be introduced or the processing order can be changed without modifying the client-side processing logic.

### Real-World Applications

**.NET / ASP.NET Core**

The middleware pipeline in ASP.NET Core follows a similar processing-chain approach.

Each middleware component can process an HTTP request, pass it to the next middleware or short-circuit the pipeline.

Examples include:

- Authentication middleware.
- Authorization middleware.
- Exception handling middleware.
- Request logging middleware.

Although ASP.NET Core middleware is not an exact implementation of the GoF pattern, it is a very practical example of the same chain-based processing concept.

**Angular**

HTTP interceptors can be chained to process HTTP requests and responses.

They can handle authentication tokens, logging, error handling and request modification.

**JavaScript / React**

The pattern can be applied to request processing pipelines, validation workflows and middleware-based architectures.

For example, Express.js middleware uses a chain-based approach where each middleware can process a request and pass control to the next middleware.