using Decorator.Refactored;
using Decorator.Refactored.Decorators;
using Decorator.Refactored.Interfaces;

Console.WriteLine("Original");

// DESIGN PATTERN: DECORATOR
// EXERCISE 1: NOTIFICATION SYSTEM
//
// SCENARIO:
// You are developing a notification system that sends messages.
// The application needs to support additional functionality,
// such as logging and message encryption.
//
// TASK — ORIGINAL IMPLEMENTATION:
//
// 1. Create a NotificationService class.
// 2. Add a public method named Send() that receives a message.
// 3. The method must simulate sending the notification using Console.WriteLine().
// 
// 4. Create a NotificationLogger class. It must log a message before the notification is sent.
//
// 5. Create an EncryptedNotificationService class. It must simulate encrypting the message before sending it.
//
// 6. In Program.cs, instantiate and use these classes.
//
// CONSTRAINTS:
//
// - Do not implement the Decorator pattern yet.
// - Do not introduce interfaces or inheritance.
// - Keep each class responsible for its own operation.
//
// GOAL:
//
// Implement a notification system with sending, logging
// and encryption capabilities.
// We will analyse the design before introducing Decorator.
{
    var notificationService = new Decorator.Original.NotificationService();
    var notificationLogger = new Decorator.Original.NotificationLogger();
    var encriptionService = new Decorator.Original.EncryptedNotificationService();

    var message = "Test Message";
    notificationLogger.Log(message);
    notificationService.Send(encriptionService.Encrypt(message));
}

// IDENTIFY
//
// 1. What problems do you see in the current implementation?
//
// 2. What happens if we need to add several additional functionalities to the notification process?
//
// 3. Where is the responsibility for coordinating these operations currently located?
//
// 4. How could we add or combine new functionalities without modifying the original NotificationService?
//
// Do not refactor the code yet.
// Focus on identifying the design problem.

// 1. I'm responsible for implementing the correct workflow
// 2. More classes need to be instantiated and the workflow becomes more complicated
// 3. The client that consumes de service
// 4. By automating the service, allowing the service to execute the required operations
//
// AI REVIEW
//
// Your analysis correctly identifies the main design problems.
//
// - The client is responsible for coordinating all operations.
// - Adding new functionalities increases the complexity of the client.
// - The workflow is tightly coupled to the client code.
// - Functionalities cannot be easily combined or reused independently.
//
// A more flexible design would allow additional behaviors
// to be added around the notification service without modifying
// its original implementation.
//
// The Decorator pattern provides this capability by wrapping an object with additional functionality.

Console.WriteLine("Decorator pattern");

// DESIGN PATTERN: DECORATOR
// EXERCISE 1: NOTIFICATION SYSTEM
//
// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Create an interface named INotificationService. It must define a Send(string message) method.
//
// 2. Make NotificationService implement INotificationService.
//
// 3. Create an abstract class named NotificationDecorator that implements INotificationService.
//    It must receive an INotificationService through its constructor.
//
// 4. Create two concrete decorators:
//    - LoggingNotificationDecorator
//    - EncryptionNotificationDecorator
//
// 5. LoggingNotificationDecorator must log the message before delegating the operation to the wrapped service.
//
// 6. EncryptionNotificationDecorator must encrypt the message
//    before delegating the operation to the wrapped service.
//
// 7. Both decorators must delegate the Send() operation to the wrapped service.
//
// 8. In Program.cs, compose the decorators around NotificationService and send a message.
//
// CONSTRAINTS:
//
// - Do not modify the original responsibility of NotificationService.
// - Do not use inheritance between concrete decorators.
// - Do not use conditional statements to select decorators.
//
// GOAL:
//
// Allow additional notification functionality to be combined
// dynamically by wrapping the notification service with decorators.
{
    // Creates the notification service
    INotificationService notificationService = new NotificationService(); 

    // Wraps it with the logging decorator
    notificationService = new LoggingNotificationDecorator(notificationService);
    // Wraps it with the encription decorator
    notificationService = new EncryptionNotificationDecorator(notificationService); 
   
    notificationService.Send("Test Message");
}