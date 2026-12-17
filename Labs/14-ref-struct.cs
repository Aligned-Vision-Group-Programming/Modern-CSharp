internal static class Lab14
{
    public static Task Run()
    {
        Span<byte> packet = stackalloc byte[] { 3, 9 };
        var header = new Header(packet);
        Console.WriteLine(header.Kind);
        packet[0] = 5;
        Console.WriteLine(header.Kind);
        return Task.CompletedTask;
    }
}

readonly ref struct Header(ReadOnlySpan<byte> bytes)
{
    private readonly ReadOnlySpan<byte> _bytes = bytes;
    public byte Kind => _bytes[0];
}
