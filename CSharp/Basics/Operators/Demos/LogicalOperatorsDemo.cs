using Operators.Examples;

namespace Operators.Demos;

// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/true-false-operators
public class LogicalOperatorsDemo
{
   
    public static void RunDemos()
    {
        // && operator (returns LaunchStatus; operator true/false determine its conditional evaluation)
        LaunchStatus okToLaunch = GetFuelLaunchStatus() && GetNavigationLaunchStatus();

        Console.WriteLine(okToLaunch ? "Ready to go!" : "Wait!");

        // & operator (evaluates both operands)
        LaunchStatus launchStatus1 = GetFuelLaunchStatus() & GetNavigationLaunchStatus();

        Console.WriteLine(launchStatus1 ? "Ready to go!" : "Wait!");

        // | operator (evaluates both operands)
        LaunchStatus launchStatus2 = GetFuelLaunchStatus() | GetNavigationLaunchStatus();

        Console.WriteLine(launchStatus2 ? "Ready to go!" : "Wait!");

        // || operator (conditional OR)
        LaunchStatus launchStatus3 = GetFuelLaunchStatus() || GetNavigationLaunchStatus();

        Console.WriteLine(launchStatus3 ? "Ready to go!" : "Wait!");

        // && and || cannot be overloaded directly.
        // They use the overloaded &, |, true and false operators
        // to implement conditional evaluation (short-circuiting)
    }

    private static LaunchStatus GetFuelLaunchStatus()
    {
        Console.WriteLine("Getting fuel launch status...");
        return LaunchStatus.Red;
    }

    private static LaunchStatus GetNavigationLaunchStatus()
    {
        Console.WriteLine("Getting navigation launch status...");
        return LaunchStatus.Yellow;
    }
}
