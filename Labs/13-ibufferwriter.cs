using System.Buffers;
using System.Text;

internal static class Lab13
{
    public static Task Run()
    {
        var output = new ArrayBufferWriter<byte>();
        IBufferWriter<byte> writer = output;
        Span<byte> space = writer.GetSpan(8);
        "OK"u8.CopyTo(space);
        writer.Advance(2);
        Console.WriteLine(Encoding.UTF8.GetString(output.WrittenSpan));
        return Task.CompletedTask;
    }
}
