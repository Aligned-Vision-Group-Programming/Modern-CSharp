[Roadmap](../../README.md) / Phase 1 · Advanced asynchronous programming

# 08 · Async synchronization primitives

**Problem** · Two writers share a file and must take turns across awaits.

**How it works** · SemaphoreSlim counts permits. WaitAsync takes one or waits. Release returns it.

**[In plain English](../../Glossary.md)** · A permit is a ticket to enter the protected section.

**Tradeoff** · Wait without occupying a thread. Release only after a successful wait, even on failure.

## Try it

[Open the runnable example](../../Labs/08-async-synchronization-primitives.cs)

```csharp
using var gate = new SemaphoreSlim(1, 1);
await gate.WaitAsync();
try
{
    Console.WriteLine(await gate.WaitAsync(0));
}
finally
{
    gate.Release();
}
Console.WriteLine(gate.CurrentCount);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 08
```

**Expect** · False → 1

**Change one thing** · Start with two permits. Return the second if acquired. Expect True and 2.

## Read the source

[runtime / SemaphoreSlim.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Threading/SemaphoreSlim.cs) · Find the list of waiting tasks. What happens on Release?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [35 · Bulkhead isolation](../05-reliability/35-bulkhead-isolation.md)

---

← [07 · ConfigureAwait](../01-async/07-configureawait.md) · [Index](../../README.md) · [09 · `Span<T>` and `Memory<T>`](../02-memory/09-span-and-memory.md) →
