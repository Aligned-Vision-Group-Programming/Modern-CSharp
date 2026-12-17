[Roadmap](../../README.md) / Phase 2 · Memory and performance

# 15 · Garbage collection internals

**Problem** · Who reclaims an object after the last reference disappears?

**How it works** · The collector follows live references from roots. Survivors can move from generation 0 to 1 and then 2.

**[In plain English](../../Glossary.md)** · Roots are starting references such as active locals. Generations group objects by survival history.

**Tradeoff** · Checking younger objects usually costs less than scanning everything. Collection can pause the app. Close files promptly yourself.

## Try it

[Open the runnable example](../../Labs/15-garbage-collection-internals.cs) · [How the collector works](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)

```csharp
var item = new object();
int before = GC.GetGeneration(item);
GC.Collect(0);
int after = GC.GetGeneration(item);
Console.WriteLine($"{before} -> {after}");
GC.KeepAlive(item);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 15
```

**Expect** · Often 0 -> 1. Timing can change the numbers.

**Change one thing** · Remove the forced collection. Compare runs. Forcing collection is only a lab technique.

## Read the source

[runtime / GC.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/GC.cs) · Follow Collect to the runtime boundary. Compare the generation argument with GetGeneration.

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in. Runtime settings differ

Related lesson · [16 · BenchmarkDotNet](../02-memory/16-benchmarkdotnet.md)

---

← [14 · ref struct](../02-memory/14-ref-struct.md) · [Index](../../README.md) · [16 · BenchmarkDotNet](../02-memory/16-benchmarkdotnet.md) →
