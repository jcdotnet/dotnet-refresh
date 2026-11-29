namespace Records.Demos;

// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/with-expression
public class RecordWithExpressionsDemo
{
    public static void RunDemos()
    {
        {
            var employee1 = new Employee(1, "John", "Developer");

            // Record class: Create a copy with a modified property
            var employee2 = employee1 with { Position = "Team Leader" };

            Console.WriteLine(employee1);
            Console.WriteLine(employee2);

            Console.WriteLine(employee1 == employee2); // False
            Console.WriteLine(ReferenceEquals(employee1, employee2)); // False

            var employee3 = employee1 with
            {
                Name = "Peter",
                Position = "Team Leader"
            };

            Console.WriteLine(employee3);

            var point1 = new Point(10, 20);

            // Record struct: Create a copy with a modified property
            var point2 = point1 with { X = 30 };

            Console.WriteLine(point1);
            Console.WriteLine(point2);

            Console.WriteLine(point1 == point2); // False
        }
        {
            // Shallow copy
            var employee1 = new EmployeeWithSkills(1, "John", ["C#", "SQL"]);
            var employee2 = employee1 with { Name = "Peter" };

            // Modify the shared list
            employee1.Skills.Add("ASP.NET Core");

            // ToString() does not display the list content
            //Console.WriteLine(employee1);
            //Console.WriteLine(employee2);

            Console.WriteLine(string.Join(", ", employee1.Skills));
            Console.WriteLine(string.Join(", ", employee2.Skills));

            Console.WriteLine(ReferenceEquals(employee1.Skills, employee2.Skills)); // True
        }
        {
            // Copy constructor
            var employee1 = new EmployeeWithSkillsCopy(1, "John", ["C#", "SQL"]);
            var employee2 = employee1 with { Name = "Peter" };

            // Modify the original list
            employee1.Skills.Add("ASP.NET Core");

            Console.WriteLine(string.Join(", ", employee1.Skills));
            Console.WriteLine(string.Join(", ", employee2.Skills));

            Console.WriteLine(ReferenceEquals(employee1.Skills, employee2.Skills)); // False

            // The compiler automatically generates a copy constructor for record classes.
            // Defining our own replaces the compiler-generated copy constructor.
        }
        {
            // Computed properties
            var rectangle1 = new Rectangle(10, 5);

            var rectangle2 = rectangle1 with { Width = 20 };

            Console.WriteLine(rectangle1.Area); // 50
            Console.WriteLine(rectangle2.Area); // 50 (unexpected)

            var rectangle3 = new RectangleWithComputedArea(10, 5);

            var rectangle4 = rectangle3 with { Width = 20 };

            Console.WriteLine(rectangle3.Area); // 50
            Console.WriteLine(rectangle4.Area); // 100
        }
    }
}
