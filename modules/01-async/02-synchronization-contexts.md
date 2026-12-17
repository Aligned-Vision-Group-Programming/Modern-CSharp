[Roadmap](../../README.md) / Phase 1 · Advanced asynchronous programming

# 02 · Synchronization contexts

**Problem** · A window must update on its own thread.

**How it works** · A context accepts callbacks through Post. A window queues them for its UI thread. This demo queues them by hand.

**[In plain English](../../Glossary.md)** · A callback is code you hand off to run later. UI means user interface.

**Tradeoff** · Keeps window updates safe. Blocking the window can prevent queued work from running.

## Try it

[Open the runnable example](../../Labs/02-synchronization-contexts.cs) · This hand-driven queue models a window’s message loop.

```csharp
var ui = new ManualContext();
ui.Post(_ => Console.WriteLine("paint"), null);
Console.WriteLine("queued");
ui.Pending.Dequeue()();
```

<details>
<summary>Show the supporting C# type</summary>

```csharp
sealed class ManualContext : SynchronizationContext
{
    public Queue<Action> Pending { get; } = new();
    public override void Post(SendOrPostCallback callback, object? state) =>
        Pending.Enqueue(() => callback(state));
}
```

</details>

```sh
dotnet run --project Labs -c Release --no-restore -- 02
```

**Expect** · queued → paint

**Change one thing** · Skip the last line. Only queued appears.

## Read the source

[runtime / SynchronizationContext.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Threading/SynchronizationContext.cs) · Compare the default Post with the manual queue. Does the default promise a specific thread?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [07 · ConfigureAwait](../01-async/07-configureawait.md)

---

← [01 · Task schedulers](../01-async/01-task-schedulers.md) · [Index](../../README.md) · [03 · `TaskCompletionSource<T>`](../01-async/03-taskcompletionsource.md) →
