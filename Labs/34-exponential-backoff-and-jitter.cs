internal static class Lab34
{
    public static Task Run()
    {
        var random = new Random(7);
        for (int attempt = 0; attempt < 5; attempt++)
        {
            int ceiling = Math.Min(800, 100 * (1 << attempt));
            int delay = random.Next(ceiling + 1);
            Console.WriteLine($"wait {delay} ms (max {ceiling})");
        }
        return Task.CompletedTask;
    }
}
