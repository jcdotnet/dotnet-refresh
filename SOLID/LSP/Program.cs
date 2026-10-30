// REQUIREMENTS:
//
// 1. Create a Rectangle class.
//    - Include Width and Height properties.
//    - Include a method to calculate its area.
//
// 2. Create a Square class that inherits from Rectangle.
//    - A square must have equal width and height.
//
// 3. In Program.cs:
//    - Create a Rectangle and assign different values to Width and Height.
//    - Create a Square and assign a value to its sides.
//    - Display the area of both shapes.
//
// IMPORTANT:
//
// - Implement the requirements as described.
// - Do not apply LSP yet.
// - Keep the implementation simple.
//
// YOUR IMPLEMENTATION:
{
    var rectangle = new LSP.Original.Rectangle()
    {
        Width = 20,
        Height = 50,
    };
    var square = new LSP.Original.Square()
    {
        Width = 20,
        Height = 20
    };
    Console.WriteLine(rectangle.GetArea());
    Console.WriteLine(square.GetArea());
}

// IDENTIFY
//
// 1. Can a Square be used wherever a Rectangle is expected?
// 2. What happens if we change the Width of a Square without changing its Height?
// 3. Does the resulting behavior respect the expected properties of a Square?
//
// JC ANALYSIS:
// 1. No, because we can assign different values to a rectangle's Width and Heights.
// 2. The object would still be a Square instance, but it would not represent a valid square
// 3. No, because a square must always have equal Width and Height.

// AI REVIEW:
//
// Your analysis is correct.
//
// - Rectangle allows Width and Height to change independently.
// - Square requires Width and Height to always be equal.
// - Inheriting from Rectangle exposes behavior that can violate the expected properties of Square.
// - Therefore, Square cannot safely preserve all the expected behavior of Rectangle.

// REFACTORING
//
// TODO:
// 1. Refactor the design to ensure that Square and Rectangle
// can be used without violating their expected behavior.
// 2. Preserve the ability to calculate the area of both shapes.
// 3. Avoid introducing unnecessary abstractions.
//
// YOUR IMPLEMENTATION:
{
    var rectangle = new LSP.Models.Rectangle()
    {
        Width = 20,
        Height = 50,
    };
    var square = new LSP.Models.Square()
    {
        Sides = 20
    };
    Console.WriteLine(rectangle.GetArea());
    Console.WriteLine(square.GetArea());
}