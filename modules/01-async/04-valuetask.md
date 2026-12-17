[Roadmap](../../README.md) / Phase 1 · Advanced asynchronous programming

# 04 · `ValueTask<T>`

**Problem** · A lookup usually has the answer immediately.

**How it works** · A ValueTask can hold a value directly or refer to pending work.

**[In plain English](../../Glossary.md)** · A cache hit means a saved answer was available. Allocation means creating storage for an object.

**Tradeoff** · Frequent hits can save a Task allocation. Await once. For sharing, call AsTask once and share that Task.

## Try it

[Open the runnable example](../../Labs/04-valuetask.cs)

```csharp
static ValueTask<int> Lookup(bool hit) =>
    hit ? new ValueTask<int>(42) : new ValueTask<int>(Fetch());
static async Task<int> Fetch()
{
    await Task.Yield();
    return 42;
}
Console.WriteLine(await Lookup(true));
Console.WriteLine(await Lookup(false));
```

```sh
dotnet run --project Labs -c Release --no-restore -- 04
```

**Expect** · 42 → 42

**Change one thing** · Return 7 from Fetch. Only the miss changes.

## Read the source

[runtime / ValueTask.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Threading/Tasks/ValueTask.cs) · Compare the constructors for a direct result and a Task.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Threading.Tasks.Extensions package

Related lesson · [03 · `TaskCompletionSource<T>`](../01-async/03-taskcompletionsource.md)

---

← [03 · `TaskCompletionSource<T>`](../01-async/03-taskcompletionsource.md) · [Index](../../README.md) · [05 · `IAsyncEnumerable<T>`](../01-async/05-iasyncenumerable.md) →
