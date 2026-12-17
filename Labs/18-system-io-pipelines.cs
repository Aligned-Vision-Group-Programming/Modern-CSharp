using System.IO.Pipelines;

internal static class Lab18
{
    public static async Task Run()
    {
        var pipe = new Pipe();
        await pipe.Writer.WriteAsync("hi"u8.ToArray());
        await pipe.Writer.CompleteAsync();
        while (true)
        {
            var read = await pipe.Reader.ReadAsync();
            Console.WriteLine(read.Buffer.Length);
            pipe.Reader.AdvanceTo(read.Buffer.End);
            if (read.IsCompleted) break;
        }
        await pipe.Reader.CompleteAsync();
    }
}
