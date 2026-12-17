using System.Buffers;
using System.Text;

internal static class Lab11
{
    public static Task Run()
    {
        var first = new Chunk("ab"u8.ToArray());
        var last = first.Append("cd"u8.ToArray());
        var message = new ReadOnlySequence<byte>(first, 0, last, 2);
        Console.WriteLine(message.IsSingleSegment);
        foreach (var part in message.Slice(1, 2))
            Console.Write(Encoding.UTF8.GetString(part.Span));
        Console.WriteLine();
        return Task.CompletedTask;
    }
}

sealed class Chunk : ReadOnlySequenceSegment<byte>
{
    public Chunk(byte[] bytes) => Memory = bytes;

    public Chunk Append(byte[] bytes)
    {
        var next = new Chunk(bytes) { RunningIndex = RunningIndex + Memory.Length };
        Next = next;
        return next;
    }
}
