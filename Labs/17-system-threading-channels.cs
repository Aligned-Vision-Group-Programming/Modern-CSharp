using System.Threading.Channels;

internal static class Lab17
{
    public static async Task Run()
    {
        var jobs = Channel.CreateBounded<string>(2);
        await jobs.Writer.WriteAsync("resize");
        await jobs.Writer.WriteAsync("save");
        jobs.Writer.Complete();
        await foreach (var job in jobs.Reader.ReadAllAsync())
            Console.WriteLine(job);
    }
}
