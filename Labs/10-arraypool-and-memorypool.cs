using System.Buffers;

internal static class Lab10
{
    public static Task Run()
    {
        var pool = ArrayPool<byte>.Shared;
        byte[] bytes = pool.Rent(4);
        try
        {
            using var owner = MemoryPool<byte>.Shared.Rent(4);
            bytes.AsSpan(0, 4).Fill(7);
            bytes.AsMemory(0, 4).CopyTo(owner.Memory);
            Console.WriteLine(owner.Memory.Span[3]);
        }
        finally
        {
            pool.Return(bytes, clearArray: true);
        }
        return Task.CompletedTask;
    }
}
