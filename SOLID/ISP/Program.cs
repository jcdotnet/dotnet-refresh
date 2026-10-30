// INTERFACE SEGREGATION PRINCIPLE (ISP)
//
// EXERCISE 1 — Document Processing System
//
// Implement a document processing system.
//
// REQUIREMENTS:
//
// 1. Create an IWorker interface.
//    - Include a Work() method.
//    - Include an Eat() method.
//
// 2. Create a HumanWorker class.
//    - Implement both methods.
//
// 3. Create a RobotWorker class.
//    - Implement both methods.
//
// 4. In Program.cs:
//    - Create one HumanWorker and one RobotWorker.
//    - Call their Work() and Eat() methods.
//
// IMPORTANT:
//
// - Implement the requirements as described.
// - Do not apply ISP yet.
// - Keep the implementation simple.
//
// YOUR IMPLEMENTATION:
using ISP.Models;

{
    var human = new ISP.Original.HumanWorker(); 
    var robot = new ISP.Original.RobotWorker();
    human.Work();
    human.Eat();
    robot.Work();
    robot.Eat();
}

// IDENTIFY
//
// 1. Does a robot really need to implement the Eat() method?
// 2. What happens when a class implements an interface containing methods that it does not need?
// 3. How could this affect the design as the system grows?
//
// JC ANALYSIS:
// 1. No, because eat is a behavior specific to humans and other living beings
// 2. This poor design leads to unnecessary and complex code that does not represent the entity we are modeling
// 3. The code can become more difficult to maintain as the system grows.
//
// AI REVIEW:
//
// Your analysis is correct.
//
// - RobotWorker does not need the Eat() method.
// - IWorker forces all classes to implement every method, even when some methods are irrelevant to them.
// - This creates unnecessary implementations and makes the design less flexible.
// - As the system grows, the interface may become increasingly difficult to maintain.

// REFACTORING — INTERFACE SEGREGATION PRINCIPLE
//
// 1. Replace the original IWorker interface with smaller, more specific interfaces.
// 2. Create an interface for working behavior.
// 3. Create an interface for eating behavior.
// 4. Make HumanWorker implement both interfaces.
// 5. Make RobotWorker implement only the interface it needs.
// 6. Update Program.cs to use the refactored classes.
//
// YOUR IMPLEMENTATION:
{
    var human = new HumanWorker();
    var robot = new RobotWorker();
    human.Work();
    human.Eat();
    robot.Work();
}