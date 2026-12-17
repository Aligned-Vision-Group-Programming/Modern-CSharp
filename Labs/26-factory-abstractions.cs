internal static class Lab26
{
    public static Task Run()
    {
        static long Report(Func<Stream> create)
        {
            using Stream output = create();
            output.WriteByte(42);
            return output.Position;
        }
        Console.WriteLine(Report(() => new MemoryStream()));
        return Task.CompletedTask;
    }
}
