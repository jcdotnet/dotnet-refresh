
Console.OutputEncoding = System.Text.Encoding.UTF8;

LongMethod.Original.OrderProcessor.ProcessOrder();

/*
 * Exercise: Long Method
 *
 * Objective:
 * Identify and refactor the Long Method code smell using the Extract Method technique.
 *
 * Scenario:
 * An order processing application that calculates product totals,
 * applies discounts, calculates shipping costs and displays an order summary.
 *
 * Tasks:
 * 1. Analyze the OrderProcessor class in the Original folder.
 * 2. Identify the different responsibilities handled by ProcessOrder().
 * 3. Refactor the method by extracting smaller, focused methods.
 * 4. Preserve the original business rules and application behavior.
 * 5. Keep the code readable and maintainable.
 *
 * Business Rules:
 * - Apply a 10% discount when the subtotal exceeds €100.
 * - Shipping costs €5 unless the discounted total exceeds €150.
 * - Shipping is free when the discounted total exceeds €150.
 *
 * Constraints:
 * - Use the Extract Method technique.
 * - Do not change the business rules.
 * - Do not introduce unnecessary abstractions.
 * - Do not use design patterns.
 *
 * Expected Result:
 * A refactored OrderProcessor class with smaller methods,
 * each focused on a specific responsibility.
 */

Console.WriteLine("Refactored");
LongMethod.Refactored.OrderProcessor.ProcessOrder();