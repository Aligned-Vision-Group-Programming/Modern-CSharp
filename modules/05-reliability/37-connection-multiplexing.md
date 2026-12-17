[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 37 · Connection multiplexing

**Problem** · Several callers need one connection without waiting to send each request.

**How it works** · Keep several requests in flight and route replies to callers. This model uses IDs. Ordered protocols such as Redis can use a queue.

**[In plain English](../../Glossary.md)** · In flight means sent and awaiting a reply. Multiplexing means multiple active requests share one connection. A protocol sets the rules for exchanging messages.

**Tradeoff** · Fewer connections. One broken connection affects many callers. This demo models routing only.

## Try it

[Open the runnable example](../../Labs/37-connection-multiplexing.cs)

```csharp
var pending = new Dictionary<int, TaskCompletionSource<string>>();
Task<string> Send(int id)
{
    var reply = new TaskCompletionSource<string>(
        TaskCreationOptions.RunContinuationsAsynchronously);
    pending.Add(id, reply);
    return reply.Task;
}
void Receive(int id, string value)
{
    if (pending.Remove(id, out var reply)) reply.SetResult(value);
}
var a = Send(1);
var b = Send(2);
Receive(2, "B");
Receive(1, "A");
Console.WriteLine(await a + await b);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 37
```

**Expect** · AB

**Change one thing** · Reverse the two Receive calls. Each caller still gets its own reply.

## Read the source

[StackExchange.Redis / PhysicalConnection.cs](https://github.com/StackExchange/StackExchange.Redis/blob/main/src/StackExchange.Redis/PhysicalConnection.cs) · Find the queue of outstanding commands. How does a reply select its waiting caller?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Pattern works. Use TryGetValue then Remove on Framework

Related lesson · [03 · `TaskCompletionSource<T>`](../01-async/03-taskcompletionsource.md)

---

← [36 · Idempotency](../05-reliability/36-idempotency.md) · [Index](../../README.md) · [38 · Structured logging](../05-reliability/38-structured-logging.md) →
