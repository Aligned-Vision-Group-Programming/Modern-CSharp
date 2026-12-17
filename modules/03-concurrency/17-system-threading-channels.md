[Roadmap](../../README.md) / Phase 3 · Concurrent architecture

# 17 · System.Threading.Channels

**Problem** · A producer creates jobs before a worker is ready.

**How it works** · One end writes items. The other waits for them. Completing the writer lets readers finish after draining the queue.

**[In plain English](../../Glossary.md)** · Producer means sender. Consumer means receiver. A bounded queue has a fixed capacity.

**Tradeoff** · Separate work rates. An unlimited queue can exhaust memory.

## Try it

[Open the runnable example](../../Labs/17-system-threading-channels.cs) · [Channels guide](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels)

```csharp
var jobs = Channel.CreateBounded<string>(2);
await jobs.Writer.WriteAsync("resize");
await jobs.Writer.WriteAsync("save");
jobs.Writer.Complete();
await foreach (var job in jobs.Reader.ReadAllAsync())
    Console.WriteLine(job);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 17
```

**Expect** · resize → save

**Change one thing** · Swap the writes. Observe the order. Start a reader before adding a third item.

## Read the source

[runtime / BoundedChannel.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Threading.Channels/src/System/Threading/Channels/BoundedChannel.cs) · Find how a write wakes a waiting reader.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Threading.Channels package and async stream support

Related lesson · [20 · Backpressure](../03-concurrency/20-backpressure.md)

---

← [16 · BenchmarkDotNet](../02-memory/16-benchmarkdotnet.md) · [Index](../../README.md) · [18 · System.IO.Pipelines](../03-concurrency/18-system-io-pipelines.md) →
