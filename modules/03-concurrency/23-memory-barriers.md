[Roadmap](../../README.md) / Phase 3 · Concurrent architecture

# 23 · Memory barriers

**Problem** · A reader needs the data promised by a ready flag.

**How it works** · Volatile.Write publishes earlier writes. A matching Volatile.Read that sees the flag keeps later reads after it.

**[In plain English](../../Glossary.md)** · A barrier limits reordering. Release publishes data. Acquire lets the reader use it.

**Tradeoff** · Useful for one-way publication. It cannot make a multi-step increment atomic.

## Try it

[Open the runnable example](../../Labs/23-memory-barriers.cs)

```csharp
int data = 0, ready = 0;
var writer = Task.Run(() =>
{
    data = 42;
    Volatile.Write(ref ready, 1);
});
while (Volatile.Read(ref ready) == 0)
    await Task.Yield();
Console.WriteLine(data);
await writer;
```

```sh
dotnet run --project Labs -c Release --no-restore -- 23
```

**Expect** · 42

**Change one thing** · Publish a second field before the flag. Read both afterward. Prefer awaiting the task in ordinary code.

## Read the source

[runtime / Volatile.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Threading/Volatile.cs) · Find the integer Read and Write overloads. Which field is marked volatile?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [22 · Lock-free programming](../03-concurrency/22-lock-free-programming.md)

---

← [22 · Lock-free programming](../03-concurrency/22-lock-free-programming.md) · [Index](../../README.md) · [24 · Immutable snapshots](../03-concurrency/24-immutable-snapshots.md) →
