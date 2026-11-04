

using Adapter.Refactored;
using Adapter.Refactored.Adapters;
using Adapter.Refactored.Interfaces;

Console.WriteLine("Original");

// DESIGN PATTERN: ADAPTER
// EXERCISE 1: PAYMENT GATEWAY INTEGRATION
//
// SCENARIO:
// Your application uses a payment service with a standard
// interface. You need to integrate an external payment provider
// whose API exposes a different method and parameter format.
//
// TASK — ORIGINAL IMPLEMENTATION:
//
// 1. Create a PaymentProcessor class.
//    It must expose a public method named ProcessPayment() that receives a decimal amount.
//
// 2. Create an ExternalPaymentGateway class.
//    It represents an external provider and exposes a method
//    named MakePayment() that receives the amount as a string.
//
// 3. Simulate the external payment operation using Console.WriteLine().
//
// 4. In Program.cs, instantiate the payment processor and
//    the external gateway, then process a payment.
//
// CONSTRAINTS:
//
// - Do not implement the Adapter pattern yet.
// - Do not introduce interfaces or inheritance.
// - Do not modify the external provider's API.
//
// GOAL:
//
// Integrate the external payment provider into the application.
// We will analyse the design problem before introducing Adapter.
decimal amount = 49.99m;
string externalAmount = "49.99";
{
    var paymentProcessor = new Adapter.Original.PaymentProcessor();
    var externalPayment = new Adapter.Original.ExternalPaymentGateway();
    
    externalPayment.MakePayment(externalAmount);
    paymentProcessor.ProcessPayment(amount);
}

// IDENTIFY
//
// 1. What incompatibility exists between PaymentProcessor and ExternalPaymentGateway?
// 2. Can PaymentProcessor use ExternalPaymentGateway directly without changing its expected interface?
// 3. What would happen if we integrated several external payment providers with different APIs?
// 4. How could we make an external provider compatible with the interface expected by our application?
//
// Do not refactor the code yet.
// Focus on identifying the design problem.

// 1. They are not integrated because their interfaces are incompatible.
// 2. PaymentProcessor cannot use ExternalPaymentGateway directly (expects different parameter)
// 3. It ould be a chaos and could make the code difficult to maintain
// 4. Maybe we could introduce an intermediate component that make the external provider compatible
// with our application's requirements
//
// AI REVIEW
//
// The main design problem is the incompatibility between
// the application's expected interface and the external provider's API.
//
// - PaymentProcessor expects a decimal amount.
// - ExternalPaymentGateway expects a string amount.
// - Their method contracts are different.
// - PaymentProcessor cannot use the external provider directly without knowing its implementation details.
//
// An Adapter can wrap the external provider and expose an interface compatible with the application.
//
// This allows the application to use external providers without modifying their original APIs.

Console.WriteLine("Adapter pattern");

// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Create an interface named IPaymentGateway.
//    It must define a ProcessPayment(decimal amount) method.
//
// 2. Make PaymentProcessor depend on IPaymentGateway
//    instead of depending on a concrete payment provider.
//
// 3. Create a PaymentGatewayAdapter that implements IPaymentGateway.
//
// 4. The adapter must receive an ExternalPaymentGateway
//    through its constructor.
//
// 5. Implement ProcessPayment(decimal amount) in the adapter.
//    It must convert the decimal amount into a string and
//    delegate the operation to the external provider's MakePayment().
//
// 6. In Program.cs, instantiate the external provider,
//    wrap it with PaymentGatewayAdapter and provide the adapter
//    to PaymentProcessor.
//
// CONSTRAINTS:
//
// - Do not modify ExternalPaymentGateway.
// - Do not change its MakePayment(string amount) method.
// - PaymentProcessor must not depend on ExternalPaymentGateway.
// - Do not introduce switch statements.
//
// GOAL:
//
// Make the external provider compatible with the interface
// expected by the application without modifying its original API.
{
    var externalGateway = new Adapter.Original.ExternalPaymentGateway();

    IPaymentGateway paymentGateway = new PaymentGatewayAdapter(externalGateway);
    var paymentProcessor = new PaymentProcessor(paymentGateway);
    paymentProcessor.ProcessPayment(amount);
}
