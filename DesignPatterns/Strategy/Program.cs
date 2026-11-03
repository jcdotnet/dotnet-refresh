using Strategy.Original;
using Strategy.Refactored;

Console.WriteLine("Original");

// DESIGN PATTERN: STRATEGY
// EXERCISE 1: PAYMENT PROCESSING SYSTEM
//
// SCENARIO:
// You are developing an e-commerce application that supports
// different payment methods.
//
// TASK — ORIGINAL IMPLEMENTATION:
//
// 1. Create a PaymentProcessor class.
// 2. Add a public method named ProcessPayment() that receives:
//    - The payment method.
//    - The payment amount.
// 3. Support the following payment methods:
//    - CreditCard
//    - PayPal
//    - BankTransfer
// 4. Use conditional statements to select the appropriate
//    payment processing logic.
// 5. Simulate each payment operation using Console.WriteLine().
//
// CONSTRAINTS:
//
// - Do not implement the Strategy pattern yet.
// - Do not introduce interfaces or inheritance.
// - Keep all payment processing logic inside PaymentProcessor.
//
// GOAL:
//
// Implement a payment processor that supports multiple
// payment methods. We will analyse its design before
// introducing the Strategy pattern.
{
    var paymentProcessor = new Strategy.Original.PaymentProcessor();
    paymentProcessor.ProcessPayment(PaymentMethod.PayPal, 1000);
}

// AI REVIEW
//
// Your implementation correctly demonstrates the initial design problem.
//
// - PaymentProcessor is responsible for processing all payment methods.
// - It uses a switch statement to select the appropriate payment logic.
// - Adding a new payment method requires modifying PaymentProcessor.
// - Payment processing logic is tightly coupled to the processor.
// - As the number of payment methods grows, the class becomes harder to maintain.
//
// The design makes it difficult to extend payment methods without
// modifying existing code.
//
// A better approach would allow each payment method to provide
// its own payment processing behavior.

// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Create an interface named IPaymentStrategy.
//    It must define a method to process a payment.
//
// 2. Create three classes implementing IPaymentStrategy:
//    - CreditCardPayment
//    - PayPalPayment
//    - BankTransferPayment
//
// 3. Each class must implement its own payment processing logic.
//    Use Console.WriteLine() to simulate the operation.
//
// 4. Refactor PaymentProcessor:
//    - It must receive an IPaymentStrategy through its constructor.
//    - It must expose a ProcessPayment() method.
//    - It must delegate payment processing to the injected strategy.
//
// 5. In Program.cs, instantiate the desired payment strategy,
//    pass it to PaymentProcessor and process a payment.
//
// CONSTRAINTS:
//
// - Do not use switch or if statements to select payment methods.
// - PaymentProcessor must not depend on concrete payment classes.
// - Do not use static methods.
//
// GOAL:
//
// Make payment processing extensible by allowing new payment
// strategies to be introduced without modifying PaymentProcessor.

Console.WriteLine("Strategy");
{
    var paymentProcessor = new Strategy.Refactored.PaymentProcessor(new PaypalPayment());
    paymentProcessor.ProcessPayment(1000);
}