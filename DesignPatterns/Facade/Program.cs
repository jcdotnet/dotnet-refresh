using Facade.Original;
using Facade.Refactored;

Console.WriteLine("Original");

// DESIGN PATTERN: FACADE
// EXERCISE 1: REPORT GENERATION SYSTEM
//
// SCENARIO:
// You are developing a system that generates reports.
// Generating a report requires several independent operations:
//
// - Retrieve data from a data source.
// - Validate the retrieved data.
// - Generate a PDF report.
// - Send the report by email.
//
// TASK — ORIGINAL IMPLEMENTATION:
//
// 1. Create the following classes:
//    - DataRetriever
//    - DataValidator
//    - PdfReportGenerator
//    - EmailSender
//
// 2. Each class must expose one public method representing
//    its responsibility. Use Console.WriteLine() to simulate
//    the operation.
//
// 3. In Program.cs, instantiate these classes and call their
//    methods individually to generate and send a report.
//
// CONSTRAINTS:
//
// - Do not implement the Facade pattern yet.
// - Do not introduce interfaces or dependency injection.
// - Keep each class responsible for its own operation.
//
// GOAL:
//
// Make the report generation process work.
// We will analyse the design problems before introducing Facade.
{
    var retriever = new DataRetriever();
    var data = retriever.Retrieve();
    
    var validator = new DataValidator();
    validator.Validate(data);
    
    var generator = new PdfReportGenerator();
    var report = generator.Generate(data);
    
    var sender = new EmailSender();
    sender.Send(report);
}

// IDENTIFY
//
// 1. What problem do you see in the current implementation?
//
// 2. What happens if another part of the application needs
//    to generate and send a report?
//
// 3. What happens if the report generation workflow changes,
//    for example, if a new operation must be added?
//
// 4. Where would you expect the coordination of these operations
//    to take place?
//
// Do not refactor the code yet.
// Focus on identifying the design problem, not proposing the solution.

// JC analyisis
// 
// 1. Several classes are instantiated just to retrieve and validate data, generate a report and send it
// 2. Other parts of the app  would also have to instantiate and coordinate all these classes
// 3. We might need to instantiate another class and modify the workflow to support the new operation.
// 4. We could introduce a single class to manage and coordinate all these operations.
//
// AI REVIEW
//
// The client code is tightly coupled to multiple subsystems.
//
// - The client must know which classes are involved.
// - The client must instantiate and coordinate each subsystem.
// - The workflow can be duplicated across different parts of the application.
// - Changes to the workflow require modifications in every place
//   that coordinates these operations.
//
// A centralized interface would simplify how clients interact
// with the report generation subsystem.

Console.WriteLine("Facade");

// TASK: Implement the ReportFacade class.
//
// 1. Create a constructor that receives these four dependencies:
//    - DataRetriever
//    - DataValidator
//    - PdfReportGenerator
//    - EmailSender
//
// 2. Add a public method named GenerateAndSendReport().
//
// 3. This method must coordinate the workflow in this order:
//    - Retrieve the data.
//    - Validate the data.
//    - Generate the PDF report.
//    - Send the report by email.
//
// 4. Use the existing methods of each subsystem.
//
// CONSTRAINTS:
// - Do not modify the existing subsystem classes.
// - Do not use static methods.
// - Do not introduce interfaces or dependency injection.
//
// GOAL:
// Provide a single, simplified entry point for generating and sending reports.
{
    var facade = new ReportFacade(
    new DataRetriever(),
    new DataValidator(),
    new PdfReportGenerator(),
    new EmailSender());

    facade.GenerateAndSendReport();
}