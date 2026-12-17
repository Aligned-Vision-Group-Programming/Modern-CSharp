using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

internal static class Lab31
{
    public static async Task Run()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Services.AddHostedService<Pulse>();
        using var host = builder.Build();
        await host.StartAsync();
        await host.StopAsync();
    }
}

sealed class Pulse : IHostedService
{
    public Task StartAsync(CancellationToken token)
    {
        Console.WriteLine("started");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken token)
    {
        Console.WriteLine("stopped");
        return Task.CompletedTask;
    }
}
