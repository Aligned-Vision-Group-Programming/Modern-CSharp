[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 36 · Idempotency

**Problem** · A lost reply causes the same order to be submitted twice.

**How it works** · Keep the result under a stable request key. Return it on a repeat.

**[In plain English](../../Glossary.md)** · Idempotent means repeating the request leaves the same intended effect.

**Tradeoff** · Prevents duplicates. This map assumes one caller and forgets on restart. In production, save the order and key together so both succeed or both fail.

## Try it

[Open the runnable example](../../Labs/36-idempotency.cs)

```csharp
var orders = new Dictionary<string, int>();
int Place(string key)
{
    if (orders.TryGetValue(key, out int id)) return id;
    return orders[key] = orders.Count + 1;
}
Console.WriteLine(Place("a"));
Console.WriteLine(Place("a"));
Console.WriteLine(orders.Count);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 36
```

**Expect** · 1 → 1 → 1

**Change one thing** · Use b on the second call. Expect 1, 2, 2. A real service should reject different order details under the same key.

## Read the source

[runtime / Dictionary.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Collections/Generic/Dictionary.cs) · Compare TryGetValue and TryAdd. Can either save an order and its key together in a database?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [34 · Exponential backoff and jitter](../05-reliability/34-exponential-backoff-and-jitter.md)

---

← [35 · Bulkhead isolation](../05-reliability/35-bulkhead-isolation.md) · [Index](../../README.md) · [37 · Connection multiplexing](../05-reliability/37-connection-multiplexing.md) →
