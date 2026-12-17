internal static class Lab01
{
    public static async Task Run()
    {
        var pair = new ConcurrentExclusiveSchedulerPair();
        var queue = new TaskFactory(pair.ExclusiveScheduler);
        int total = 0;
        await Task.WhenAll(queue.StartNew(() => total++),
                           queue.StartNew(() => total++));
        pair.Complete();
        await pair.Completion;
        Console.WriteLine(total);
    }
}
