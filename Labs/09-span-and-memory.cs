internal static class Lab09
{
    public static async Task Run()
    {
        int[] data = [1, 2, 3];
        Memory<int> tail = data.AsMemory(1);
        await Task.Yield();
        Span<int> view = tail.Span;
        view[0] = 8;
        Console.WriteLine(string.Join(",", data));
    }
}
