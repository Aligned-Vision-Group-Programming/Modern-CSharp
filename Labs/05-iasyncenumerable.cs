internal static class Lab05
{
    public static async Task Run()
    {
        static async IAsyncEnumerable<int> Pages()
        {
            yield return 1;
            await Task.Yield();
            yield return 2;
        }
        await foreach (int page in Pages())
            Console.WriteLine(page);
    }
}
