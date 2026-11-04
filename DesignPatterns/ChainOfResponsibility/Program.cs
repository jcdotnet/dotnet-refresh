using ChainOfResponsibility.Refactored.Handlers;

Console.WriteLine("Original");

// DESIGN PATTERN: CHAIN OF RESPONSIBILITY
// EXERCISE 1: REQUEST PROCESSING
//
// ORIGINAL IMPLEMENTATION:
//
// TASK:
//
// 1. Create a class named Request with:
//    - A Username property.
//    - An IsAuthenticated property.
//    - An IsValid property.
//    - An IsAuthorized property.
//
// 2. In Program.cs, create two different Request instances with different combinations of values.
//
// 3. Implement the request processing logic directly
//    in Program.cs.
//
// 4. A request must pass all three checks:
//    - Authentication
//    - Validation
//    - Authorization
//
// 5. Display whether each request is approved or rejected.
//
// GOAL:
//
// Observe how the client coordinates all processing steps
// and handles the different checks.
//
// Do not apply the Chain of Responsibility pattern yet.
{
    var johnRequest = new ChainOfResponsibility.Original.Request()
    { Username = "John Doe", IsAuthenticated = true, IsValid = true, IsAuthorized = false };
    var janeRequest = new ChainOfResponsibility.Original.Request()
    { Username = "Jane Doe", IsAuthenticated = true, IsValid = true, IsAuthorized = true };

    PrintRequestStatus(johnRequest);
    PrintRequestStatus(janeRequest);

    static void PrintRequestStatus(ChainOfResponsibility.Original.Request request )
    {
        if (request.IsAuthenticated && request.IsValid && request.IsAuthorized)
        {
            Console.WriteLine($"{request.Username}: Request approved.");
        }
        else
        {
            Console.WriteLine($"{request.Username}: Request rejected.");
        }
    }
}
// AI REVIEW
//
// The current implementation centralizes all request processing logic inside Program.cs.
//
// The client is responsible for executing each check: authentication, validation and authorization.
//
// As the number of processing steps grows, this logic can become more complex and difficult to maintain.
//
// Adding or changing processing steps requires modifying the centralized processing logic.
//
// The Chain of Responsibility pattern allows each handler
// to process a request and pass it to the next handler.
//
// This separates processing responsibilities and reduces
// coupling between the client and individual processing steps.

Console.WriteLine("Chain of Responsability");

// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Create an abstract class named RequestHandler.
//    It must:
//    - Hold a reference to the next handler.
//    - Define a method to set the next handler.
//    - Define an abstract Handle(Request request) method.
//
// 2. Create three concrete handlers:
//    - AuthenticationHandler
//    - ValidationHandler
//    - AuthorizationHandler
//
// 3. Each handler must:
//    - Check its corresponding Request property.
//    - Reject the request if the check fails.
//    - Pass the request to the next handler if the check succeeds.
//
// 4. If a handler has no next handler and the request passes
//    all checks, the request must be approved.
//
// 5. Update Program.cs to:
//    - Create the handlers.
//    - Connect them in the following order:
//      Authentication -> Validation -> Authorization.
//    - Send each request to the first handler.
//
// CONSTRAINTS:
//
// - Each handler must be responsible for only one check.
// - Program.cs must not contain the request validation logic.
// - Do not use switch statements.
//
// GOAL:
//
// Decouple the request processing steps and allow them
// to be connected into a processing chain.
{
    var johnRequest = new ChainOfResponsibility.Original.Request()
    { Username = "John Doe", IsAuthenticated = true, IsValid = true, IsAuthorized = false };
    var janeRequest = new ChainOfResponsibility.Original.Request()
    { Username = "Jane Doe", IsAuthenticated = true, IsValid = true, IsAuthorized = true };

    var authenticationHandler = new AuthenticationHandler();
    var validationHandler = new ValidationHandler();
    var authorizationHandler = new AuthorizationHandler();

    authenticationHandler.SetNext(validationHandler).SetNext(authorizationHandler);

    authenticationHandler.Handle(johnRequest);
    authenticationHandler.Handle(janeRequest);
}
