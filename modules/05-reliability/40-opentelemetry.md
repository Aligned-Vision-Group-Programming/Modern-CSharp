[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 40 · OpenTelemetry

**Problem** · Send timing data to different monitoring tools without rewriting business code.

**How it works** · ActivitySource names the producer. A tracing provider listens to selected sources. An exporter sends completed spans onward.

**[In plain English](../../Glossary.md)** · Telemetry means measurements from running software. A span records one timed step. An exporter sends it to a destination.

**Tradeoff** · Switch destinations centrally. Collecting everything adds overhead. With no listener, StartActivity can return null.

## Try it

[Open the runnable example](../../Labs/40-opentelemetry.cs)

```csharp
using var source = new ActivitySource("Store");
using var provider = Sdk.CreateTracerProviderBuilder()
    .AddSource("Store")
    .AddConsoleExporter()
    .Build();
using var span = source.StartActivity("pack");
span?.SetTag("items", 3);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 40
```

**Expect** · A console span named pack with an items tag of 3 and a generated trace ID

**Change one thing** · Change only AddSource to Other. The provider stops listening to Store.

## Read the source

[opentelemetry-dotnet / TracerProviderSdk.cs](https://github.com/open-telemetry/opentelemetry-dotnet/blob/main/src/OpenTelemetry/Trace/TracerProviderSdk.cs) · Find the listener that selects which activity sources to observe.

- **.NET 10** · OpenTelemetry.Exporter.Console package
- **.NET Framework 4.8** · Use compatible OpenTelemetry and OpenTelemetry.Exporter.Console packages

Related lesson · [39 · Distributed tracing](../05-reliability/39-distributed-tracing.md)

---

← [39 · Distributed tracing](../05-reliability/39-distributed-tracing.md) · [Index](../../README.md) · [41 · Source generators](../05-reliability/41-source-generators.md) →
