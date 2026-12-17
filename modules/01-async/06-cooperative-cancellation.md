[Roadmap](../../README.md) / Phase 1 · Advanced asynchronous programming

# 06 · Cooperative cancellation

**Problem** · A user cancels a report midway.

**How it works** · The source signals a token. Work checks that token at safe stopping points.

**[In plain English](../../Glossary.md)** · A token is a shared stop signal. Cooperative means the worker chooses when to check.

**Tradeoff** · Lets work clean up. Ignoring the token lets work continue.

## Try it

[Open the runnable example](../../Labs/06-cooperative-cancellation.cs)

```csharp
using var stop = new CancellationTokenSource();
var token = stop.Token;
stop.Cancel();
try
{
    await Task.Delay(10, token);
    Console.WriteLine("finished");
}
catch (OperationCanceledException) when (token.IsCancellationRequested)
{
    Console.WriteLine("stopped");
}
```

```sh
dotnet run --project Labs -c Release --no-restore -- 06
```

**Expect** · stopped

**Change one thing** · Remove Cancel. Expect finished.

## Read the source

[runtime / CancellationTokenSource.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Threading/CancellationTokenSource.cs) · Look for how Cancel wakes registered callbacks.

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [31 · Hosted services](../04-design/31-hosted-services.md)

---

← [05 · `IAsyncEnumerable<T>`](../01-async/05-iasyncenumerable.md) · [Index](../../README.md) · [07 · ConfigureAwait](../01-async/07-configureawait.md) →
