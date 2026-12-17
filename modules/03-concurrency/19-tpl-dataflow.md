[Roadmap](../../README.md) / Phase 3 · Concurrent architecture

# 19 · TPL Dataflow

**Problem** · A job needs separate conversion and output stages.

**How it works** · Link blocks so one stage sends its results to the next. Forward completion to finish the chain.

**[In plain English](../../Glossary.md)** · TPL means Task Parallel Library. A block is a worker with an inbox.

**Tradeoff** · Tune stages separately. Handle errors and cap queue sizes in real services.

## Try it

[Open the runnable example](../../Labs/19-tpl-dataflow.cs)

```csharp
var doubleIt = new TransformBlock<int, int>(n => n * 2);
var show = new ActionBlock<int>(n => Console.WriteLine(n));
doubleIt.LinkTo(show, new DataflowLinkOptions { PropagateCompletion = true });
await doubleIt.SendAsync(4);
doubleIt.Complete();
await show.Completion;
```

```sh
dotnet run --project Labs -c Release --no-restore -- 19
```

**Expect** · 8

**Change one thing** · Send 5 before completing. Expect another line with 10.

## Read the source

[runtime / TransformBlock.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Threading.Tasks.Dataflow/src/Blocks/TransformBlock.cs) · Trace how a transformed value reaches the output queue.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Threading.Tasks.Dataflow package

Related lesson · [17 · System.Threading.Channels](../03-concurrency/17-system-threading-channels.md)

---

← [18 · System.IO.Pipelines](../03-concurrency/18-system-io-pipelines.md) · [Index](../../README.md) · [20 · Backpressure](../03-concurrency/20-backpressure.md) →
