internal static class Lab08
{
    public static async Task Run()
    {
        using var gate = new SemaphoreSlim(1, 1);
        await gate.WaitAsync();
        try
        {
            Console.WriteLine(await gate.WaitAsync(0));
        }
        finally
        {
            gate.Release();
        }
        Console.WriteLine(gate.CurrentCount);
    }
}
