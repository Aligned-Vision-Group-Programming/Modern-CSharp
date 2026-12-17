using System.Text.RegularExpressions;

internal static class Lab41
{
    public static Task Run()
    {
        Console.WriteLine(Codes.Order().IsMatch("AB12"));
        Console.WriteLine(Codes.Order().IsMatch("ab12"));
        return Task.CompletedTask;
    }
}

static partial class Codes
{
    [GeneratedRegex(@"\A[A-Z]{2}[0-9]{2}\z")]
    public static partial Regex Order();
}
