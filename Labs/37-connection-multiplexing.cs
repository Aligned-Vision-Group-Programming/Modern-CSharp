internal static class Lab37
{
    public static async Task Run()
    {
        var pending = new Dictionary<int, TaskCompletionSource<string>>();
        Task<string> Send(int id)
        {
            var reply = new TaskCompletionSource<string>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            pending.Add(id, reply);
            return reply.Task;
        }
        void Receive(int id, string value)
        {
            if (pending.Remove(id, out var reply)) reply.SetResult(value);
        }
        var a = Send(1);
        var b = Send(2);
        Receive(2, "B");
        Receive(1, "A");
        Console.WriteLine(await a + await b);
    }
}
