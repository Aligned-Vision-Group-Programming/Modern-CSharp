internal static class Lab32
{
    public static Task Run()
    {
        Console.WriteLine(Labels.Format(7));
        Console.WriteLine(Labels.Format(7, "D3"));
        return Task.CompletedTask;
    }
}

static class Labels
{
    public static string Format(int value) => Format(value, "D");
    public static string Format(int value, string format) => value.ToString(format);
}
