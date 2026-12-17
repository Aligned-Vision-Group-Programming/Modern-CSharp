using System.Threading.Channels;

internal static class Lab21
{
    public static async Task Run()
    {
        var inbox = Channel.CreateUnbounded<int>();
        async Task<int> Account()
        {
            int balance = 0;
            await foreach (int change in inbox.Reader.ReadAllAsync())
                balance += change;
            return balance;
        }
        var result = Account();
        inbox.Writer.TryWrite(10);
        inbox.Writer.TryWrite(-3);
        inbox.Writer.Complete();
        Console.WriteLine(await result);
    }
}
