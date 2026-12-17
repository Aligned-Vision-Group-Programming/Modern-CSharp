internal static class Lab02
{
    public static Task Run()
    {
        var ui = new ManualContext();
        ui.Post(_ => Console.WriteLine("paint"), null);
        Console.WriteLine("queued");
        ui.Pending.Dequeue()();
        return Task.CompletedTask;
    }
}

sealed class ManualContext : SynchronizationContext
{
    public Queue<Action> Pending { get; } = new();
    public override void Post(SendOrPostCallback callback, object? state) =>
        Pending.Enqueue(() => callback(state));
}
