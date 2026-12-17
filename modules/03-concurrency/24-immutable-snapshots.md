[Roadmap](../../README.md) / Phase 3 · Concurrent architecture

# 24 · Immutable snapshots

**Problem** · A request should see consistent settings during a reload.

**How it works** · Build a replacement map. Publish its reference in one step. Existing readers keep the old map.

**[In plain English](../../Glossary.md)** · Immutable means unchanged after creation. A snapshot is one saved version.

**Tradeoff** · Readers can share a version safely. Updates cost memory. Multiple writers need coordination.

## Try it

[Open the runnable example](../../Labs/24-immutable-snapshots.cs)

```csharp
var current = ImmutableDictionary<string, int>.Empty.Add("limit", 5);
var request = Volatile.Read(ref current);
var updated = current.SetItem("limit", 9);
Volatile.Write(ref current, updated);
Console.WriteLine(request["limit"]);
Console.WriteLine(current["limit"]);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 24
```

**Expect** · 5 → 9

**Change one thing** · Ignore the return value of SetItem on current. Its limit stays 9.

## Read the source

[runtime / ImmutableDictionary_2.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Collections.Immutable/src/System/Collections/Immutable/ImmutableDictionary_2.cs) · Follow SetItem. Look for how unchanged parts of the old map are reused.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Collections.Immutable package

Related lesson · [29 · Dependency injection lifetimes](../04-design/29-dependency-injection-lifetimes.md)

---

← [23 · Memory barriers](../03-concurrency/23-memory-barriers.md) · [Index](../../README.md) · [25 · Options pattern](../04-design/25-options-pattern.md) →
