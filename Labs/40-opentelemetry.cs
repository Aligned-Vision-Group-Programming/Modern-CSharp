using System.Diagnostics;
using OpenTelemetry;
using OpenTelemetry.Trace;

internal static class Lab40
{
    public static Task Run()
    {
        using var source = new ActivitySource("Store");
        using var provider = Sdk.CreateTracerProviderBuilder()
            .AddSource("Store")
            .AddConsoleExporter()
            .Build();
        using var span = source.StartActivity("pack");
        span?.SetTag("items", 3);
        return Task.CompletedTask;
    }
}
