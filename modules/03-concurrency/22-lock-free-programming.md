[Roadmap](../../README.md) / Phase 3 · Concurrent architecture

# 22 · Lock-free programming

**Problem** · Two workers may claim the same last ticket.

**How it works** · CompareExchange replaces a value only if it still matches the observed value. Retry after a lost race.

**[In plain English](../../Glossary.md)** · Atomic means other threads see one indivisible change. Lock-free means some worker can progress even if another pauses.

**Tradeoff** · Avoid waiting for a lock on a small update. An unlucky worker may retry many times.

## Try it

[Open the runnable example](../../Labs/22-lock-free-programming.cs)

```csharp
int tickets = 1;
bool Claim()
{
    while (true)
    {
        int seen = Volatile.Read(ref tickets);
        if (seen == 0) return false;
        if (Interlocked.CompareExchange(ref tickets, seen - 1, seen) == seen)
            return true;
    }
}
var claims = await Task.WhenAll(Task.Run(Claim), Task.Run(Claim));
Console.WriteLine(claims.Count(won => won));
```

```sh
dotnet run --project Labs -c Release --no-restore -- 22
```

**Expect** · 1

**Change one thing** · Start with two tickets. Both claims succeed.

## Read the source

[runtime / ConcurrentStack.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Collections.Concurrent/src/System/Collections/Concurrent/ConcurrentStack.cs) · Find the CompareExchange retry in Push. What happens when another worker wins?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [23 · Memory barriers](../03-concurrency/23-memory-barriers.md)

---

← [21 · Actor model](../03-concurrency/21-actor-model.md) · [Index](../../README.md) · [23 · Memory barriers](../03-concurrency/23-memory-barriers.md) →
