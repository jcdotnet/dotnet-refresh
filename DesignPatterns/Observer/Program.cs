using Observer.Refactored.Models;

Console.WriteLine("Original");

// DESIGN PATTERN: OBSERVER
// EXERCISE 1: PRODUCT NOTIFICATIONS
//
// ORIGINAL IMPLEMENTATION:
//
// TASK:
//
// 1. Create a class named Product. It must have a Name property and an IsAvailable property.
//
// 2. Create a class named User.
//    It must have a Name property and a ReceiveNotification()
//    method that displays a notification in the console.
//
// 3. In Program.cs, create one Product and three User instances.
//
// 4. When the product becomes available, manually notify
//    each user by calling ReceiveNotification().
//
// GOAL:
//
// Observe how the Product class or the client must know
// about every user that needs to receive a notification.
//
// Do not apply the Observer pattern yet.
{
    var product = new Observer.Original.Product() { Name = "Laptop" };
    var user1 = new Observer.Original.User() { Name = "John Doe" };
    var user2 = new Observer.Original.User() { Name = "Jane Doe" };
    var user3 = new Observer.Original.User() { Name = "Alice" };
    
    product.IsAvailable = true;
    user1.ReceiveNotification(product.Name);
    user2.ReceiveNotification(product.Name);
    user3.ReceiveNotification(product.Name);
}

// IDENTIFY
//
// 1. What is the main responsibility of Program.cs when the product becomes available?
// 2. What happens if we add more users who want to receive product notifications?
// 3. Should the Product class or the client need to know about every user who wants to receive notifications?
// 4. How could we decouple the product availability logic from the notification recipients?
//
// 1. With this implementation, Program.cs has to manually notify each user
// 2. The code becomes complex and difficult to maintain
// 3. No, notifying users should not be the Product class's responsibility
// 4. By creating a component that notifies subscribed users whenever the product becomes available.
//
// AI REVIEW
//
// The main design problem is the tight coupling between
// the product availability logic and the notification recipients.
//
// Program.cs must know every user and notify them individually.
//
// Adding or removing users requires modifying the notification logic.
//
// The Observer pattern allows objects to subscribe to notifications
// and receive updates automatically when the subject's state changes.
//
// This decouples the subject from its observers.

Console.WriteLine("Observer");

// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Create an interface named IObserver. It must define an Update(string productName) method.
//
// 2. Create an interface named ISubject. It must define methods to:
//    - Subscribe an observer.
//    - Unsubscribe an observer.
//    - Notify all subscribed observers.
//
// 3. Make User implement IObserver.
//    Implement Update() to display a notification.
//
// 4. Make Product implement ISubject.
//    It must maintain a collection of observers.
//
// 5. When the product becomes available, notify all subscribed observers automatically.
//
// 6. Update Program.cs to:
//    - Create the product and users.
//    - Subscribe the users to the product.
//    - Change the product availability.
//    - Verify that subscribed users receive notifications.
//    - Unsubscribe one user and verify that they no longer
//      receive notifications.
//
// CONSTRAINTS:
//
// - Product must not depend on the concrete User class.
// - Product must not know the identity of its observers.
// - Do not manually notify users from Program.cs.
//
// GOAL:
//
// Decouple the product availability logic from the notification
// recipients using the Observer pattern.
{
    var product = new Product() { Name = "Laptop" };
    var user1 = new User() { Name = "John Doe" };
    var user2 = new User() { Name = "Jane Doe" };
    var user3 = new User() { Name = "Alice" };
    
    product.Subscribe(user1);
    product.Subscribe(user2);
    product.Subscribe(user3);

    product.IsAvailable = true; // call Notify()

    product.Unsubscribe(user1);
    product.Unsubscribe(user2);

    product.IsAvailable = false;    // should not notify
    product.IsAvailable = true;     // should notify to user 3 only
    product.Unsubscribe(user3);
}