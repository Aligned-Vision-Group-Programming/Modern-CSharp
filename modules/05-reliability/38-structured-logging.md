[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 38 · Structured logging

**Problem** · Find every message for one order without parsing sentences.

**How it works** · A fixed template names fields. A logging provider can store those names and values separately.

**[In plain English](../../Glossary.md)** · A provider sends logs somewhere. JSON is text organized into named values.

**Tradeoff** · Search by field. Avoid sensitive data and keep field names consistent.

## Try it

[Open the runnable example](../../Labs/38-structured-logging.cs)

```csharp
using var logs = LoggerFactory.Create(b => b.AddJsonConsole());
var log = logs.CreateLogger("Orders");
log.LogInformation("Packed order {OrderId}", 42);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 38
```

**Expect** · One JSON record with OrderId set to 42 in State

**Change one thing** · Replace the template with an interpolated string. Look for the missing separate OrderId field.

## Read the source

[runtime / JsonConsoleFormatter.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/Microsoft.Extensions.Logging.Console/src/JsonConsoleFormatter.cs) · Find the loop that writes individual state properties.

- **.NET 10** · ASP.NET Core shared framework
- **.NET Framework 4.8** · Microsoft.Extensions.Logging.Console package

Related lesson · [39 · Distributed tracing](../05-reliability/39-distributed-tracing.md)

---

← [37 · Connection multiplexing](../05-reliability/37-connection-multiplexing.md) · [Index](../../README.md) · [39 · Distributed tracing](../05-reliability/39-distributed-tracing.md) →
