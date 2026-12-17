[Roadmap](../../README.md) / Phase 4 · Framework and library design

# 31 · Hosted services

**Problem** · A background worker should start and stop with the application.

**How it works** · The host calls StartAsync and StopAsync on registered services. BackgroundService gives a running loop a stop token.

**[In plain English](../../Glossary.md)** · A host manages application lifetime. A worker runs outside the request path.

**Tradeoff** · Centralized shutdown. A worker that ignores cancellation can delay exit.

## Try it

[Open the runnable example](../../Labs/31-hosted-services.cs) · Pulse prints a message in each host callback.

```csharp
var builder = Host.CreateApplicationBuilder();
builder.Logging.ClearProviders();
builder.Services.AddHostedService<Pulse>();
using var host = builder.Build();
await host.StartAsync();
await host.StopAsync();
```

<details>
<summary>Show the supporting C# type</summary>

```csharp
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
```

</details>

```sh
dotnet run --project Labs -c Release --no-restore -- 31
```

**Expect** · started → stopped

**Change one thing** · Print a line between StartAsync and StopAsync. Observe where the host hands control back.

## Read the source

[runtime / Host.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/Microsoft.Extensions.Hosting/src/Internal/Host.cs) · Find the order in which hosted services stop.

- **.NET 10** · ASP.NET Core shared framework
- **.NET Framework 4.8** · Microsoft.Extensions.Hosting package

Related lesson · [06 · Cooperative cancellation](../01-async/06-cooperative-cancellation.md)

---

← [30 · Resource ownership](../04-design/30-resource-ownership.md) · [Index](../../README.md) · [32 · API design and versioning](../04-design/32-api-design-and-versioning.md) →
