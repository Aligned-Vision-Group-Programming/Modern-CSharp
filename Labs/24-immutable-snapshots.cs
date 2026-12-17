using System.Collections.Immutable;

internal static class Lab24
{
    public static Task Run()
    {
        var current = ImmutableDictionary<string, int>.Empty.Add("limit", 5);
        var request = Volatile.Read(ref current);
        var updated = current.SetItem("limit", 9);
        Volatile.Write(ref current, updated);
        Console.WriteLine(request["limit"]);
        Console.WriteLine(current["limit"]);
        return Task.CompletedTask;
    }
}
