internal static class Lab35
{
    public static async Task Run()
    {
        using var exports = new SemaphoreSlim(1, 1);
        using var checkout = new SemaphoreSlim(1, 1);
        await exports.WaitAsync();
        try
        {
            Console.WriteLine(await exports.WaitAsync(0));
            if (await checkout.WaitAsync(0))
            {
                try { Console.WriteLine("checkout accepted"); }
                finally { checkout.Release(); }
            }
        }
        finally { exports.Release(); }
    }
}
