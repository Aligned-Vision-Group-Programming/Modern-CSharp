internal static class Lab27
{
    public static async Task Run()
    {
        static async Task Around(Func<Task> next)
        {
            Console.WriteLine("before");
            await next();
            Console.WriteLine("after");
        }
        await Around(() =>
        {
            Console.WriteLine("request");
            return Task.CompletedTask;
        });
    }
}
