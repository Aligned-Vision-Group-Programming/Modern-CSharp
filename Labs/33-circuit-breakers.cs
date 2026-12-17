internal static class Lab33
{
    public static Task Run()
    {
        int failures = 0, retryAt = 0;
        void Call(int now, bool healthy)
        {
            if (now < retryAt) { Console.WriteLine("blocked"); return; }
            if (healthy) { failures = 0; Console.WriteLine("ok"); return; }
            Console.WriteLine("failed");
            if (++failures >= 2) retryAt = now + 5;
        }
        Call(0, false);
        Call(1, false);
        Call(2, true);
        Call(6, true);
        return Task.CompletedTask;
    }
}
