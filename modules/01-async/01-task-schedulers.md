[Roadmap](../../README.md) / Phase 1 · Advanced asynchronous programming

# 01 · Task schedulers

**Problem** · Two jobs must take turns. Who decides when they run?

**How it works** · This scheduler queues tasks. This pair lets exclusive jobs run one at a time.

**[In plain English](../../Glossary.md)** · A task represents work. A scheduler decides when and where to run it. Exclusive means no other job on this pair runs alongside it.

**Tradeoff** · Run short updates in order. A long job delays the queue, and an async job can yield its turn.

## Try it

[Open the runnable example](../../Labs/01-task-schedulers.cs)

```csharp
var pair = new ConcurrentExclusiveSchedulerPair();
var queue = new TaskFactory(pair.ExclusiveScheduler);
int total = 0;
await Task.WhenAll(queue.StartNew(() => total++),
                   queue.StartNew(() => total++));
pair.Complete();
await pair.Completion;
Console.WriteLine(total);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 01
```

**Expect** · 2

**Change one thing** · Queue a third increment. Expect 3.

## Read the source

[runtime / ConcurrentExclusiveSchedulerPair.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Threading/Tasks/ConcurrentExclusiveSchedulerPair.cs) · Find the check that keeps exclusive work from overlapping concurrent work.

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [02 · Synchronization contexts](../01-async/02-synchronization-contexts.md)

---

[Start](../../README.md) · [Index](../../README.md) · [02 · Synchronization contexts](../01-async/02-synchronization-contexts.md) →
