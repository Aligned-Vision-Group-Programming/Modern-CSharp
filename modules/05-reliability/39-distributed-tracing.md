[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 39 · Distributed tracing

**Problem** · Which part of a request spent time waiting?

**How it works** · Nested activities share a trace ID. Each child records its parent. Across services, forward the trace context in request headers.

**[In plain English](../../Glossary.md)** · A trace follows one request. A span is one timed step. Activity represents a span. Headers carry extra details such as the trace ID.

**Tradeoff** · Reconstruct the path across services. Missing headers break the chain. This demo stays in one process.

## Try it

[Open the runnable example](../../Labs/39-distributed-tracing.cs)

```csharp
using var order = new Activity("order").SetIdFormat(ActivityIdFormat.W3C).Start();
using var stock = new Activity("stock").Start();
Console.WriteLine(order.TraceId == stock.TraceId);
Console.WriteLine(order.SpanId == stock.ParentSpanId);
Console.WriteLine(order.SpanId == stock.SpanId);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 39
```

**Expect** · True → True → False

**Change one thing** · Start a third Activity while stock is active. Its parent is stock.

## Read the source

[runtime / Activity.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Diagnostics.DiagnosticSource/src/System/Diagnostics/Activity.cs) · Find Start and the selection of the current parent.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Diagnostics.DiagnosticSource package

Related lesson · [40 · OpenTelemetry](../05-reliability/40-opentelemetry.md)

---

← [38 · Structured logging](../05-reliability/38-structured-logging.md) · [Index](../../README.md) · [40 · OpenTelemetry](../05-reliability/40-opentelemetry.md) →
