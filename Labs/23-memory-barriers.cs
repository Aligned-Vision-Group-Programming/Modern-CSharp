internal static class Lab23
{
    public static async Task Run()
    {
        int data = 0, ready = 0;
        var writer = Task.Run(() =>
        {
            data = 42;
            Volatile.Write(ref ready, 1);
        });
        while (Volatile.Read(ref ready) == 0)
            await Task.Yield();
        Console.WriteLine(data);
        await writer;
    }
}
