[Roadmap](../../README.md) / Phase 1 · Advanced asynchronous programming

# 03 · `TaskCompletionSource<T>`

**Problem** · A device reports completion through an event. Callers want to await it.

**How it works** · Expose Task to readers. Give the event handler TrySetResult to finish it once.

**[In plain English](../../Glossary.md)** · A continuation is code that resumes after await. This option prevents the setter from running waiting continuations directly.

**Tradeoff** · Bridges events to await. Handle failure and cancellation too, or callers may wait forever.

## Try it

[Open the runnable example](../../Labs/03-taskcompletionsource.cs)

```csharp
var ready = new TaskCompletionSource<int>(
    TaskCreationOptions.RunContinuationsAsynchronously);
Task<int> reading = ready.Task;
ready.TrySetResult(21);
Console.WriteLine(ready.TrySetResult(99));
Console.WriteLine(await reading);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 03
```

**Expect** · False → 21

**Change one thing** · Replace the first result with 30. The second still loses.

## Read the source

[runtime / TaskCompletionSource_T.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Threading/Tasks/TaskCompletionSource_T.cs) · Follow TrySetResult into the underlying task. Which object stores the answer?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in. Use 4.6+ for this option

Related lesson · [37 · Connection multiplexing](../05-reliability/37-connection-multiplexing.md)

---

← [02 · Synchronization contexts](../01-async/02-synchronization-contexts.md) · [Index](../../README.md) · [04 · `ValueTask<T>`](../01-async/04-valuetask.md) →
