using System.Text;

internal static class Lab30
{
    public static Task Run()
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, new UTF8Encoding(false),
                                             1024, leaveOpen: true))
            writer.Write("ok");
        Console.WriteLine(stream.Length);
        return Task.CompletedTask;
    }
}
