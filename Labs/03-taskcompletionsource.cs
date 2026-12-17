internal static class Lab03
{
    public static async Task Run()
    {
        var ready = new TaskCompletionSource<int>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> reading = ready.Task;
        ready.TrySetResult(21);
        Console.WriteLine(ready.TrySetResult(99));
        Console.WriteLine(await reading);
    }
}
