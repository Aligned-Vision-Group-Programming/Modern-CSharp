internal static class Lab28
{
    public static Task Run()
    {
        Func<string, string> greet = name => $"Hello {name}";
        static Func<string, string> Excited(Func<string, string> inner) =>
            name => inner(name) + "!";
        var friendly = Excited(greet);
        Console.WriteLine(greet("Jo"));
        Console.WriteLine(friendly("Jo"));
        return Task.CompletedTask;
    }
}
