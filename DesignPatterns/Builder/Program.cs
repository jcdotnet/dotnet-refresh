using Builder.Original;
using Builder.Refactored;

Console.WriteLine("Builder");

// DESIGN PATTERN: BUILDER
// EXERCISE 1: COMPUTER CONFIGURATION
//
// ORIGINAL IMPLEMENTATION:
//
// TASK:
//
// 1. Create a class named Computer with the following properties:
//    - CPU
//    - RAM
//    - Storage
//    - GPU
//
// 2. Create two different Computer instances in Program.cs.
//    Configure each instance with different component values.
//
// 3. Display the configuration of both computers.
//
// GOAL:
//
// Observe how objects with multiple configuration options
// are created and initialized.
//
// Do not apply the Builder pattern yet.
{
    var pc1 = new Computer()
    {
        CPU = "Intel Core i7",
        RAM = 32,
        Storage = 512,
        GPU = "NVIDIA GeForce RTX 4070"
    };
    var pc2 = new Computer()
    {
        CPU = "AMD Ryzen 7",
        RAM = 32,
        Storage = 512,
        GPU = "AMD Radeon RX 7800 XT"
    };
    Console.WriteLine(pc1);
    Console.WriteLine(pc2);
}

// IDENTIFY
//
// 1. What happens when a Computer object has many configuration options?
//
// 2. What problems could arise when creating complex objects using object initializers?
//
// 3. How could we simplify the object creation process
//    while keeping the configuration flexible?
//
// AI REVIEW
//
// The current implementation uses object initializers to configure Computer instances.
//
// This approach works well for objects with a small number of properties.
//
// However, as the number of configuration options and construction
// requirements grows, object creation can become more complex.
//
// The client is responsible for knowing which properties need
// to be configured and how to initialize the object.
//
// The Builder pattern separates the construction process from the final object representation.
//
// It allows complex objects to be constructed step by step,
// providing better control over the construction process.

Console.WriteLine("Builder pattern");


// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Create a class named ComputerBuilder.
//
// 2. Add methods to configure each Computer component:
//    - SetCPU()
//    - SetRAM()
//    - SetStorage()
//    - SetGPU()
//
// 3. Each configuration method must return the builder
//    instance to allow method chaining.
//
// 4. Create a Build() method that returns a Computer instance
//    with the configured values.
//
// 5. Update Program.cs to create two different computers
//    using ComputerBuilder.
//
// CONSTRAINTS:
//
// - Do not use object initializers in Program.cs.
// - ComputerBuilder must be responsible for constructing Computer.
// - Keep Computer independent from ComputerBuilder.
//
// GOAL:
//
// Separate the construction process from the final Computer object
// and allow flexible, step-by-step configuration.
{   
    var pc1 = new ComputerBuilder()
        .SetCPU("Intel Core i7").SetRAM(32).SetStorage(512).SetGPU("NVIDIA GeForce RTX 4070").Build();
    var pc2 = new ComputerBuilder()
        .SetCPU("AMD Ryzen 7").SetRAM(32).SetStorage(512).SetGPU("AMD Radeon RX 7800 XT").Build();

    Console.WriteLine(pc1);
    Console.WriteLine(pc2);
}
