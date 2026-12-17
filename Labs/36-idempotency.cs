internal static class Lab36
{
    public static Task Run()
    {
        var orders = new Dictionary<string, int>();
        int Place(string key)
        {
            if (orders.TryGetValue(key, out int id)) return id;
            return orders[key] = orders.Count + 1;
        }
        Console.WriteLine(Place("a"));
        Console.WriteLine(Place("a"));
        Console.WriteLine(orders.Count);
        return Task.CompletedTask;
    }
}
