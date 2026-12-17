internal static class Lab07
{
    public static async Task Run()
    {
        Task<int> answer = Task.FromResult(6);
        int before = Environment.CurrentManagedThreadId;
        int value = await answer.ConfigureAwait(false);
        Console.WriteLine(value);
        Console.WriteLine(before == Environment.CurrentManagedThreadId);
    }
}
