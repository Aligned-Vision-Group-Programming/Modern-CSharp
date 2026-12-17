internal static class Lab06
{
    public static async Task Run()
    {
        using var stop = new CancellationTokenSource();
        var token = stop.Token;
        stop.Cancel();
        try
        {
            await Task.Delay(10, token);
            Console.WriteLine("finished");
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            Console.WriteLine("stopped");
        }
    }
}
