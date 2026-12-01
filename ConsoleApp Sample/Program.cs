///////////////////////////////////////فایل MathHelper.cs

namespace CommonUtils;

public static class MathHelper
{
    public static int Add(int a, int b)
    {
        return a + b;
    }
}

///////////////////////////////////////////فایل StringHelper.cs

namespace CommonUtils;

public static class StringHelper
{
    public static string ReverseString(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        char[] arr = input.ToCharArray();
        Array.Reverse(arr);

        return new string(arr);
    }
}

///////////////////////////////////////فایل Program.cs
using CommonUtils;

namespace ConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        var input = "Dotnet";

        var reversed = StringHelper.ReverseString(input);
        var sum = MathHelper.Add(3, 5);

        Console.WriteLine($"Reversed: {reversed}");
        Console.WriteLine($"Sum: {sum}");
    }
}


///////////////////////////////////////
