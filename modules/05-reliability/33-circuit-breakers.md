[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 33 · Circuit breakers

**Problem** · A failing dependency keeps receiving expensive calls.

**How it works** · Closed lets calls through. Open rejects them. Half-open permits a recovery probe after a pause.

**[In plain English](../../Glossary.md)** · A probe is a trial call to see if the service recovered.

**Tradeoff** · Fail quickly during outages. A long pause may reject healthy calls. This model uses one caller and a simulated clock.

## Try it

[Open the runnable example](../../Labs/33-circuit-breakers.cs) · [Polly circuit breaker guide](https://www.pollydocs.org/strategies/circuit-breaker.html)

```csharp
int failures = 0, retryAt = 0;
void Call(int now, bool healthy)
{
    if (now < retryAt) { Console.WriteLine("blocked"); return; }
    if (healthy) { failures = 0; Console.WriteLine("ok"); return; }
    Console.WriteLine("failed");
    if (++failures >= 2) retryAt = now + 5;
}
Call(0, false);
Call(1, false);
Call(2, true);
Call(6, true);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 33
```

**Expect** · failed → failed → blocked → ok

**Change one thing** · Fail the probe at 6. A call at 7 is blocked again.

## Read the source

[Polly / CircuitBreaker](https://github.com/App-vNext/Polly/tree/main/src/Polly.Core/CircuitBreaker) · Find the state controller. How does it limit simultaneous recovery probes?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Pattern works directly. Polly.Core provides a full implementation

Related lesson · [34 · Exponential backoff and jitter](../05-reliability/34-exponential-backoff-and-jitter.md)

---

← [32 · API design and versioning](../04-design/32-api-design-and-versioning.md) · [Index](../../README.md) · [34 · Exponential backoff and jitter](../05-reliability/34-exponential-backoff-and-jitter.md) →
