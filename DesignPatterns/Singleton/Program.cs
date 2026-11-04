using Singleton.Refactored;

Console.WriteLine("Original");

// DESIGN PATTERN: SINGLETON
// EXERCISE 1: APPLICATION CONFIGURATION
//
// ORIGINAL IMPLEMENTATION:
//
// TASK:
//
// 1. Create a class named ApplicationConfiguration. It must have a property named ApplicationName.
//
// 2. Create two instances of ApplicationConfiguration in Program.cs.
//
// 3. Assign a different ApplicationName to each instance.
//
// 4. Print both application names and compare the instances.
//
// GOAL:
//
// Observe what happens when multiple instances of a class
// represent application-wide configuration.
//
// Do not apply the Singleton pattern yet.
{
    var config1 = new Singleton.Original.ApplicationConfiguration() { ApplicationName = "My Application" };
    var config2 = new Singleton.Original.ApplicationConfiguration() { ApplicationName = "This is my app" };

    Console.WriteLine(config1);
    Console.WriteLine(config2);
}

// IDENTIFY
//
// 1. What happens when different parts of the application create their own ApplicationConfiguration instances?
//
// 2. Why could having multiple configuration instances become a problem in an application?
//
// 3. What should the application guarantee about the ApplicationConfiguration instance?

// 1. They don't share the same configuration instance and can set different values for the same app setting.
// 2. Already explained above.
// 3. We should only have one app config instance.
//
// AI REVIEW
//
// The main design problem is that multiple instances of
// ApplicationConfiguration can hold different configuration values.
//
// This can lead to inconsistent application settings across different parts of the application.
//
// The application should have a single shared instance of ApplicationConfiguration.
//
// The Singleton pattern provides a way to ensure that
// a class has only one instance and provides a global access point to it.

Console.WriteLine("Singleton pattern");

// TASK — REFACTORED IMPLEMENTATION:
//
// 1. Refactor ApplicationConfiguration to implement Singleton.
//
// 2. Make its constructor private to prevent external instantiation.
//
// 3. Create a private static instance of ApplicationConfiguration.
//
// 4. Expose that instance through a public static property named Instance.
//
// 5. Update Program.cs to access the configuration through ApplicationConfiguration.Instance.
//
// 6. Access the instance multiple times and verify that all references point to the same object.
//
// CONSTRAINTS:
//
// - Do not allow external code to instantiate ApplicationConfiguration.
// - Do not create additional ApplicationConfiguration instances.
//
// GOAL:
//
// Ensure that the application uses a single shared ApplicationConfiguration instance.
{
    var config1 = ApplicationConfiguration.Instance;
    var config2 = ApplicationConfiguration.Instance;

    config1.ApplicationName = "My Application";

    Console.WriteLine(config2);
    Console.WriteLine(config1 == config2);
}

