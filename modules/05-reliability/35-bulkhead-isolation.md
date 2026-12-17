[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 35 · Bulkhead isolation

**Problem** · A flood of exports should leave capacity for checkout.

**How it works** · Assign each workload its own limit. Reject extra work when its permits run out.

**[In plain English](../../Glossary.md)** · A bulkhead is a divider that keeps trouble in one compartment.

**Tradeoff** · Protects unrelated work. Reserved slots may sit idle. Shared resources can still run out.

## Try it

[Open the runnable example](../../Labs/35-bulkhead-isolation.cs)

```csharp
using var exports = new SemaphoreSlim(1, 1);
using var checkout = new SemaphoreSlim(1, 1);
await exports.WaitAsync();
try
{
    Console.WriteLine(await exports.WaitAsync(0));
    if (await checkout.WaitAsync(0))
    {
        try { Console.WriteLine("checkout accepted"); }
        finally { checkout.Release(); }
    }
}
finally { exports.Release(); }
```

```sh
dotnet run --project Labs -c Release --no-restore -- 35
```

**Expect** · False → checkout accepted

**Change one thing** · Try the checkout request against exports instead. It cannot enter.

## Read the source

[runtime / ConcurrencyLimiter.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Threading.RateLimiting/src/System/Threading/RateLimiting/ConcurrencyLimiter.cs) · Find the permit limit and queue limit. Which controls active work?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [20 · Backpressure](../03-concurrency/20-backpressure.md)

---

← [34 · Exponential backoff and jitter](../05-reliability/34-exponential-backoff-and-jitter.md) · [Index](../../README.md) · [36 · Idempotency](../05-reliability/36-idempotency.md) →
