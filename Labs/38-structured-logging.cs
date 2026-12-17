using Microsoft.Extensions.Logging;

internal static class Lab38
{
    public static Task Run()
    {
        using var logs = LoggerFactory.Create(b => b.AddJsonConsole());
        var log = logs.CreateLogger("Orders");
        log.LogInformation("Packed order {OrderId}", 42);
        return Task.CompletedTask;
    }
}
