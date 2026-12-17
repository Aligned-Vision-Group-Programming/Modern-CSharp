using System.Diagnostics;

internal static class Lab39
{
    public static Task Run()
    {
        using var order = new Activity("order").SetIdFormat(ActivityIdFormat.W3C).Start();
        using var stock = new Activity("stock").Start();
        Console.WriteLine(order.TraceId == stock.TraceId);
        Console.WriteLine(order.SpanId == stock.ParentSpanId);
        Console.WriteLine(order.SpanId == stock.SpanId);
        return Task.CompletedTask;
    }
}
