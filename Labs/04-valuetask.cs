internal static class Lab04
{
    public static async Task Run()
    {
        static ValueTask<int> Lookup(bool hit) =>
            hit ? new ValueTask<int>(42) : new ValueTask<int>(Fetch());
        static async Task<int> Fetch()
        {
            await Task.Yield();
            return 42;
        }
        Console.WriteLine(await Lookup(true));
        Console.WriteLine(await Lookup(false));
    }
}
