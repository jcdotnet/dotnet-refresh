using DIP.Services;

// DEPENDENCY INVERSION PRINCIPLE (DIP)
//
// EXERCISE 1 — Notification System
//
// Implement a notification system.
//
// REQUIREMENTS:
//
// 1. Create an EmailSender class.
//    - Include a Send() method that receives a message.
//    - Display the message in the console.
//
// 2. Create a NotificationService class.
//    - It must receive an EmailSender through its constructor.
//    - Include a Notify() method that sends a message using EmailSender.
//
// 3. In Program.cs:
//    - Create an EmailSender.
//    - Create a NotificationService.
//    - Send a notification.
//
// IMPORTANT:
//
// - Implement the requirements as described.
// - Do not apply DIP yet.
// - Do not introduce interfaces or additional abstractions.
// - Keep the implementation simple.
//
// YOUR IMPLEMENTATION:
{ 
    var emailSender = new DIP.Original.EmailSender();
    var notificationService = new DIP.Original.NotificationService(emailSender);
    notificationService.Notify("This is a test message");
}

// IDENTIFY
//
// 1. What happens if we want to send notifications through SMS instead of email?
// 2. Which class would need to change?
// 3. What dependency does NotificationService have on EmailSender?
//
// AI REVIEW:
// - NotificationService is tightly coupled to the concrete EmailSender class.
// - If we want to use another notification mechanism, such as SMS, we would need to modify NotificationService.
// - The high-level module (NotificationService) depends directly on a low-level implementation (EmailSender).
// - This makes the system less flexible and harder to extend.

// REFACTORING — DEPENDENCY INVERSION PRINCIPLE
//
// TODO:
//
// 1. Introduce an abstraction for sending notifications.
// 2. Make EmailSender implement that abstraction.
// 3. Make NotificationService depend on the abstraction instead of EmailSender.
// 4. Ensure that different notification implementations can be used
//    without modifying NotificationService.
//
// YOUR IMPLEMENTATION:
{
    var emailSender = new EmailSender();
    var notificationService = new NotificationService(emailSender);
    notificationService.Notify("This is a test message");
}

// AI REVIEW:
//
// Your implementation is correct.
//
// - IMessageSender defines the abstraction for sending messages.
// - EmailSender implements that abstraction.
// - NotificationService depends on IMessageSender instead of EmailSender.
// - New notification mechanisms can be introduced without modifying NotificationService.
// - Program.cs is responsible for creating and connecting the dependencies.