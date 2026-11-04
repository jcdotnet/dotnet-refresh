using Proxy.Refactored;
using Proxy.Refactored.Interfaces;

Console.WriteLine("Original");

// DESIGN PATTERN: PROXY
// EXERCISE 1: PROTECTED DOCUMENT ACCESS
//
// ORIGINAL IMPLEMENTATION:
//
// TASK:
//
// 1. Create a class named Document with:
//    - A Title property.
//    - A Content property.
//    - A Display() method that prints the document content.
//
// 2. Create two Document instances with different content.
//
// 3. Access and display both documents directly from Program.cs.
//
// GOAL:
//
// Observe how the application currently provides access
// to documents without any access control.
//
// Do not apply the Proxy pattern yet.
{
    var doc1 = new Proxy.Original.Document()
    {
        Title = "Public Documentation",
        Content = "This document contains public documentation"
    };
    doc1.Display();

    var doc2 = new Proxy.Original.Document()
    {
        Title = "Confidential Documentation",
        Content = "This document contains confidential documentation"
    };
    doc2.Display();
}

// AI REVIEW
//
// The current implementation allows direct access to every document,
// regardless of its confidentiality or the user's permissions.
//
// The Document class is responsible for displaying its content,
// but it does not control who can access it.
//
// If access control is required, we would need to modify the
// document implementation or introduce access checks elsewhere.
//
// The Proxy pattern provides an intermediate object that controls
// access to the real document.
//
// The proxy implements the same interface as the real subject
// and can perform additional operations, such as access validation,
// before delegating the request to the real object.

Console.WriteLine("Proxy pattern");

// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Create an interface named IDocument. It must define a Display() method.
//
// 2. Make Document implement IDocument.
//
// 3. Create a class named DocumentProxy that implements IDocument.
//
// 4. DocumentProxy must receive a Document through its constructor.
//
// 5. Add a property named IsAuthorized to DocumentProxy.
//
// 6. Implement Display() in DocumentProxy:
//    - If the user is authorized, delegate the operation to Document.
//    - Otherwise, display an access denied message.
//
// 7. Update Program.cs to access documents through DocumentProxy.
//
// CONSTRAINTS:
//
// - Do not modify the document content or its Display() implementation.
// - DocumentProxy must implement the same interface as Document.
// - Program.cs must interact with IDocument rather than depending
//   directly on DocumentProxy.
//
// GOAL:
//
// Control access to the real document through an intermediate object
// without modifying the original Document implementation.
{
    var doc1 = new Document()
    {
        Title = "Public Documentation",
        Content = "This document contains public documentation"
    };
    IDocument publicProxy = new DocumentProxy(doc1)
    {
        IsAuthorized = true
    };
    publicProxy.Display();

    var doc2 = new Document()
    {
        Title = "Confidential Documentation",
        Content = "This document contains confidential documentation"
    };
    IDocument confidentialProxy = new DocumentProxy(doc2)
    {
        IsAuthorized = false
    };
    // The Proxy does not prevent the client from accesing the original Document object directly,
    // This call would still valid: doc2.Display();
    // In real apps, the client should not have direct access to the Document instance
    confidentialProxy.Display();
}