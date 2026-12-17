internal static class Lab15
{
    public static Task Run()
    {
        var item = new object();
        int before = GC.GetGeneration(item);
        GC.Collect(0);
        int after = GC.GetGeneration(item);
        Console.WriteLine($"{before} -> {after}");
        GC.KeepAlive(item);
        return Task.CompletedTask;
    }
}
