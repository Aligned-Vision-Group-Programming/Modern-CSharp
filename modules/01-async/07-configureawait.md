[Roadmap](../../README.md) / Phase 1 · Advanced asynchronous programming

# 07 · ConfigureAwait

**Problem** · A library can finish reading data anywhere. A window may need its own thread.

**How it works** · For an incomplete Task, false skips requesting the original context or special scheduler for this await.

**[In plain English](../../Glossary.md)** · Capture means remembering where to resume. A context can route work back to a window’s thread.

**Tradeoff** · Avoid unnecessary scheduling in independent code. A thread switch is never guaranteed. Keep UI access on the UI thread.

## Try it

[Open the runnable example](../../Labs/07-configureawait.cs) · [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)

```csharp
Task<int> answer = Task.FromResult(6);
int before = Environment.CurrentManagedThreadId;
int value = await answer.ConfigureAwait(false);
Console.WriteLine(value);
Console.WriteLine(before == Environment.CurrentManagedThreadId);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 07
```

**Expect** · 6 → True

**Change one thing** · Use true. An already finished task still continues immediately.

## Read the source

[runtime / TaskAwaiter.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Runtime/CompilerServices/TaskAwaiter.cs) · Follow continueOnCapturedContext into the scheduling code.

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [02 · Synchronization contexts](../01-async/02-synchronization-contexts.md)

---

← [06 · Cooperative cancellation](../01-async/06-cooperative-cancellation.md) · [Index](../../README.md) · [08 · Async synchronization primitives](../01-async/08-async-synchronization-primitives.md) →
