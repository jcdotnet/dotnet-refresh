using System.Text;

namespace Strings.Demos;

// String Builder (Mutable)
// https://learn.microsoft.com/en-us/dotnet/api/system.text.stringbuilder?view=net-9.0
public class StringBuilderDemo
{
    public static void RunDemo()
    {

        string[] words = ["Too", "bad", "I", "hid", "a", "boot"];

        StringBuilder sentence = new();

        foreach (string word in words) sentence.Append(word.ToLower().Trim());

        //var reverse = string.Join("", sentence.ToString().Reverse().ToArray());
        string reverse = new([.. sentence.ToString().Reverse()]);

        Console.WriteLine($"Palindrome: {reverse == sentence.ToString()}");     // True

        // Note: StringBuilder is mutable, so Append() modifies the existing instance.
        // Note: StringBuilder is useful when building or modifying strings repeatedly,
        // especially inside loops, as it avoids creating a new string for every operation.
    }
}
