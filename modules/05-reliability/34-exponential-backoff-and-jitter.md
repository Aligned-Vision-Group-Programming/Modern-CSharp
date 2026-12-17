[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 34 · Exponential backoff and jitter

**Problem** · Retrying clients can all hit a struggling service together.

**How it works** · Double the delay ceiling after each failure. Pick a random wait up to that ceiling.

**[In plain English](../../Glossary.md)** · Backoff means waiting longer. Jitter is random variation that spreads retries out.

**Tradeoff** · Reduces retry bursts but adds delay. Limit attempts and retry only operations safe to repeat.

## Try it

[Open the runnable example](../../Labs/34-exponential-backoff-and-jitter.cs)

```csharp
var random = new Random(7);
for (int attempt = 0; attempt < 5; attempt++)
{
    int ceiling = Math.Min(800, 100 * (1 << attempt));
    int delay = random.Next(ceiling + 1);
    Console.WriteLine($"wait {delay} ms (max {ceiling})");
}
```

```sh
dotnet run --project Labs -c Release --no-restore -- 34
```

**Expect** · Five proposed waits with ceilings of 100, 200, 400, 800 and 800 ms

**Change one thing** · Change the seed from 7 to 8. The waits change while the ceilings stay fixed. Use independent seeds in production.

## Read the source

[Polly / Retry](https://github.com/App-vNext/Polly/tree/main/src/Polly.Core/Retry) · Find the delay calculation. Compare jitter choices with this uniform draw.

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [36 · Idempotency](../05-reliability/36-idempotency.md)

---

← [33 · Circuit breakers](../05-reliability/33-circuit-breakers.md) · [Index](../../README.md) · [35 · Bulkhead isolation](../05-reliability/35-bulkhead-isolation.md) →
