using System.Buffers;
using System.Text;

internal static class Lab12
{
    public static Task Run()
    {
        var input = new ReadOnlySequence<byte>("red,blue"u8.ToArray());
        var reader = new SequenceReader<byte>(input);
        if (reader.TryReadTo(out ReadOnlySequence<byte> field, (byte)','))
            Console.WriteLine(Encoding.UTF8.GetString(field.FirstSpan));
        Console.WriteLine(reader.Remaining);
        return Task.CompletedTask;
    }
}
