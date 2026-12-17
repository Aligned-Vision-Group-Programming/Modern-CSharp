[Roadmap](../../README.md) / Phase 3 · Concurrent architecture

# 20 · Backpressure

**Problem** · Incoming work is faster than storage.

**How it works** · A full bounded channel leaves the next write pending until space opens.

**[In plain English](../../Glossary.md)** · Backpressure means making the sender slow down when the receiver falls behind.

**Tradeoff** · Bounds queued items. Callers must await writes or pending work can still pile up.

## Try it

[Open the runnable example](../../Labs/20-backpressure.cs)

```csharp
var q = Channel.CreateBounded<int>(1);
await q.Writer.WriteAsync(1);
var next = q.Writer.WriteAsync(2);
Console.WriteLine(next.IsCompleted);
Console.WriteLine(await q.Reader.ReadAsync());
await next;
Console.WriteLine(await q.Reader.ReadAsync());
```

```sh
dotnet run --project Labs -c Release --no-restore -- 20
```

**Expect** · False → 1 → 2

**Change one thing** · Set capacity to 2. The second write now finishes immediately.

## Read the source

[runtime / BoundedChannel.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Threading.Channels/src/System/Threading/Channels/BoundedChannel.cs) · Find the Wait case for a full queue. Compare it with DropOldest.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Threading.Channels package

Related lesson · [35 · Bulkhead isolation](../05-reliability/35-bulkhead-isolation.md)

---

← [19 · TPL Dataflow](../03-concurrency/19-tpl-dataflow.md) · [Index](../../README.md) · [21 · Actor model](../03-concurrency/21-actor-model.md) →
