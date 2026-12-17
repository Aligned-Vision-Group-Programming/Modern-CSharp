[Roadmap](../../README.md) / Phase 1 · Advanced asynchronous programming

# 05 · `IAsyncEnumerable<T>`

**Problem** · Show the first search result while later ones are loading.

**How it works** · Each await foreach step asks for another item. yield return pauses the producer there.

**[In plain English](../../Glossary.md)** · An async stream is a series of values that may arrive over time.

**Tradeoff** · Start early and stop early. A slow consumer delays this producer.

## Try it

[Open the runnable example](../../Labs/05-iasyncenumerable.cs)

```csharp
static async IAsyncEnumerable<int> Pages()
{
    yield return 1;
    await Task.Yield();
    yield return 2;
}
await foreach (int page in Pages())
    Console.WriteLine(page);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 05
```

**Expect** · 1 → 2

**Change one thing** · Break after printing the first page. The second is never requested.

## Read the source

[runtime / IAsyncEnumerable.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Collections/Generic/IAsyncEnumerable.cs) · Find GetAsyncEnumerator. Follow its return type to MoveNextAsync.

- **.NET 10** · Built in
- **.NET Framework 4.8** · Microsoft.Bcl.AsyncInterfaces package and C# 8+

Related lesson · [17 · System.Threading.Channels](../03-concurrency/17-system-threading-channels.md)

---

← [04 · `ValueTask<T>`](../01-async/04-valuetask.md) · [Index](../../README.md) · [06 · Cooperative cancellation](../01-async/06-cooperative-cancellation.md) →
