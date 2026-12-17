using System.Threading.Channels;

internal static class Lab20
{
    public static async Task Run()
    {
        var q = Channel.CreateBounded<int>(1);
        await q.Writer.WriteAsync(1);
        var next = q.Writer.WriteAsync(2);
        Console.WriteLine(next.IsCompleted);
        Console.WriteLine(await q.Reader.ReadAsync());
        await next;
        Console.WriteLine(await q.Reader.ReadAsync());
    }
}
