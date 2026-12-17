[Roadmap](../../README.md) / Phase 3 · Concurrent architecture

# 21 · Actor model

**Problem** · Several callers want to update one balance safely.

**How it works** · Only one loop owns the balance. Other code sends changes as messages.

**[In plain English](../../Glossary.md)** · An actor is a worker with private data and a mailbox for incoming messages.

**Tradeoff** · One writer simplifies updates. A slow message delays everyone behind it.

## Try it

[Open the runnable example](../../Labs/21-actor-model.cs)

```csharp
var inbox = Channel.CreateUnbounded<int>();
async Task<int> Account()
{
    int balance = 0;
    await foreach (int change in inbox.Reader.ReadAllAsync())
        balance += change;
    return balance;
}
var result = Account();
inbox.Writer.TryWrite(10);
inbox.Writer.TryWrite(-3);
inbox.Writer.Complete();
Console.WriteLine(await result);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 21
```

**Expect** · 7

**Change one thing** · Add a deposit of 5 before completion. Expect 12.

## Read the source

[orleans / Scheduler](https://github.com/dotnet/orleans/tree/main/src/Orleans.Runtime/Scheduler) · Look for WorkItemGroup. Compare scheduling one actor’s tasks with this single loop.

- **.NET 10** · Built in
- **.NET Framework 4.8** · Pattern works on Framework. Use System.Threading.Channels for this mailbox

Related lesson · [24 · Immutable snapshots](../03-concurrency/24-immutable-snapshots.md)

---

← [20 · Backpressure](../03-concurrency/20-backpressure.md) · [Index](../../README.md) · [22 · Lock-free programming](../03-concurrency/22-lock-free-programming.md) →
