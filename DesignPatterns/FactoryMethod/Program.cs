using FactoryMethod.Original;
using FactoryMethod.Original.Models;
using FactoryMethod.Refactored;
using FactoryMethod.Refactored.Factories;

Console.WriteLine("Original");

// DESIGN PATTERN: FACTORY METHOD
// EXERCISE 1: NOTIFICATION SYSTEM
//
// SCENARIO:
// You are developing an application that supports different
// notification channels: Email, SMS and Push notifications.
//
// TASK — ORIGINAL IMPLEMENTATION:
//
// 1. Create a NotificationService class.
// 2. Add a public method named SendNotification() that receives:
//    - The notification type.
//    - The message.
// 3. Support the following notification types:
//    - Email
//    - SMS
//    - Push
// 4. Use conditional statements to instantiate the appropriate
//    notification class and send the message.
// 5. Create separate classes for each notification channel.
// 6. Simulate sending notifications using Console.WriteLine().
//
// CONSTRAINTS:
//
// - Do not implement Factory Method yet.
// - Do not introduce interfaces or inheritance.
// - Keep object creation and notification dispatching
//   inside NotificationService.
//
// GOAL:
//
// Implement a notification service that supports multiple
// notification channels. We will analyse its design before
// introducing Factory Method.
{
    var notificationService = new FactoryMethod.Original.NotificationService();
    notificationService.SendNotification(NotificationType.Email, "Test message");
    notificationService.SendNotification(NotificationType.Push, "Test message");
    notificationService.SendNotification(NotificationType.SMS, "Test message");
}

// IDENTIFY
//
// 1. What problems do you see in the current implementation?
//
// 2. What happens if we introduce a new notification type?
//
// 3. Which class is responsible for creating notification objects?
//
// 4. How could we separate object creation from notification processing?
//
// Do not refactor the code yet.
// Focus on identifying the design problem.

// 1. The service is hihly coupled to the notification types
// 2. We need to modify SendNotification() to to support a new notification type
// 3. NotificationService (SendNotification()) is responsible for creating the notification objects
// 4. We can introduce a method that is reponsible for creating the notification objects
// 
// AI REVIEW
//
// Your analysis correctly identifies the main design problem.
//
// - NotificationService is tightly coupled to concrete notification classes.
// - It is responsible for both object creation and notification processing.
// - Adding a new notification type requires modifying SendNotification().
// - Object creation logic is mixed with the service's main responsibility.
//
// Separating object creation from notification processing would make the design easier to extend and maintain.
//
// Factory Method provides a way to delegate object creation to specialized factory implementations.

Console.WriteLine("Factory Method");

// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Create an interface named INotification.
//    It must define a Send(string message) method.
//
// 2. Make the existing notification classes implement INotification.
//
// 3. Create an abstract class named NotificationFactory.
//    It must declare a factory method that returns INotification.
//
// 4. Create a concrete factory for each notification type:
//    - EmailNotificationFactory
//    - SmsNotificationFactory
//    - PushNotificationFactory
//
// 5. Each concrete factory must override the factory method
//    and return the corresponding notification object.
//
// 6. Refactor NotificationService to receive a NotificationFactory
//    through its constructor.
//
// 7. NotificationService must use the factory method to create
//    the notification and then send the message.
//
// 8. In Program.cs, instantiate the appropriate factory,
//    provide it to NotificationService and send a notification.
//
// CONSTRAINTS:
//
// - Do not use switch statements to create notification objects.
// - NotificationService must not instantiate concrete notification classes.
// - Keep notification creation inside the factories.
//
// GOAL:
//
// Separate object creation from notification processing,
// allowing different notification implementations to be created
// without modifying NotificationService.
{
    var factory = new EmailNotificationFactory();
    //var factory = new SmsNotificationFactory();
    //var factory = new PushNotificationFactory();
    var notificationService = new FactoryMethod.Refactored.NotificationService(factory);
    notificationService.SendNotification("Test message");
}