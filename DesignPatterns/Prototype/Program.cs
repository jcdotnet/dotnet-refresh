using Prototype.Refactored;

Console.WriteLine("Original");

// DESIGN PATTERN: PROTOTYPE
// EXERCISE 1: GAME CHARACTER CREATION
//
// ORIGINAL IMPLEMENTATION:
//
// TASK:
//
// 1. Create a class named GameCharacter with:
//    - Name
//    - Health
//    - Strength
//    - Weapon
//
// 2. Create two GameCharacter instances with different values.
//
// 3. Imagine you want to create a new character based on
//    an existing character, keeping most of its configuration.
//
// GOAL:
//
// Observe how creating similar objects requires repeating
// their configuration.
//
// Do not apply the Prototype pattern yet.
{
    var warrior = new Prototype.Original.GameCharacter()
    {
        Name = "Warrior",
        Health = 100,
        Strength = 80,
        Weapon = "Sword"
    };

    var eliteWarrior = new Prototype.Original.GameCharacter()
    {
        Name = "Elite Warrior",
        Health = 70,
        Strength = 100,
        Weapon = "Sword"
    };
}

// AI REVIEW
//
// 1. Code Duplication
// Each character is created manually, requiring all properties to be configured every time.
//
// 2. Repeated Configuration
// Creating characters with similar configurations involves repeating property assignments.
//
// 3. Maintainability
// Adding new properties to GameCharacter requires updating each object initialization manually.
//
// 4. No Cloning Mechanism
// There is no mechanism to create a new character by copying an existing instance.
//
// REFACTORING OPPORTUNITY
// Apply the Prototype pattern to create new objects by cloning
// existing instances, avoiding repeated manual initialization.

Console.WriteLine("Prototype");

// REFACTORED - PROTOTYPE PATTERN
//
// Refactor the GameCharacter class to implement the Prototype pattern.
//
// Requirements:
// 1. Implement a cloning mechanism that allows creating new GameCharacter instances from existing ones.
// 2. The cloned character must have the same property values as the original.
// 3. Modifying the cloned character must not modify the original character.
// 4. Demonstrate the cloning mechanism in Program.cs.
//
// Goal:
// Avoid manually initializing every property when creating characters with similar configurations.
{
    var warrior = new GameCharacter()
    {
        Name = "Warrior",
        Health = 100,
        Strength = 80,
        Weapon = "Sword"
    };

    var warriorClone = warrior.Clone();

    warriorClone.Name = "Elite Warrior";
    warriorClone.Strength = 100;

    Console.WriteLine(warrior.Name);
    Console.WriteLine(warriorClone.Name);

    Console.WriteLine(warrior.Strength);
    Console.WriteLine(warriorClone.Strength);

    Console.WriteLine(warrior == warriorClone);
}