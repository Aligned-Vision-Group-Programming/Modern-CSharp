internal static class Lab22
{
    public static async Task Run()
    {
        int tickets = 1;
        bool Claim()
        {
            while (true)
            {
                int seen = Volatile.Read(ref tickets);
                if (seen == 0) return false;
                if (Interlocked.CompareExchange(ref tickets, seen - 1, seen) == seen)
                    return true;
            }
        }
        var claims = await Task.WhenAll(Task.Run(Claim), Task.Run(Claim));
        Console.WriteLine(claims.Count(won => won));
    }
}
