[Roadmap](../../README.md) / Phase 2 · Memory and performance

# 16 · BenchmarkDotNet

**Problem** · Which way of reading a prefix creates less garbage?

**How it works** · The runner warms up code, repeats measurements and summarizes timings. MemoryDiagnoser tracks memory use.

**[In plain English](../../Glossary.md)** · Warm-up means practice runs before counting results. Allocation means reserving new storage.

**Tradeoff** · Compare equivalent work in Release. This quick demo shares the runner process. Use isolated runs for serious measurements.

## Try it

[Open the runnable example](../../Labs/16-benchmarkdotnet.cs) · [BenchmarkDotNet](https://benchmarkdotnet.org/) compares copying the first five letters with viewing them in place.

```csharp
[InProcess, MemoryDiagnoser]
public class PrefixBench
{
    private readonly string _text = "order-123";

    [Benchmark(Baseline = true)]
    public bool Copy() => _text.Substring(0, 5) == "order";

    [Benchmark]
    public bool View() => _text.AsSpan(0, 5).SequenceEqual("order");
}
```

```csharp
BenchmarkRunner.Run<PrefixBench>();
```

```sh
dotnet run --project Labs -c Release --no-restore -- 16
```

**Expect** · A results table with time and allocated bytes per call. One .NET 10 run showed 32 bytes for Copy and no measured allocation for View. Your results can vary.

**Change one thing** · Compare the Allocated column. Change both lengths to 3 and both expected strings to ord. Rerun.

## Read the source

[BenchmarkDotNet / Engines](https://github.com/dotnet/BenchmarkDotNet/tree/master/src/BenchmarkDotNet/Engines) · Find the warm-up stage and the stage that measures actual work.

- **.NET 10** · BenchmarkDotNet package
- **.NET Framework 4.8** · Use a BenchmarkDotNet release targeting Framework 4.8 or .NET Standard 2.0

Related lesson · [09 · `Span<T>` and `Memory<T>`](../02-memory/09-span-and-memory.md)

---

← [15 · Garbage collection internals](../02-memory/15-garbage-collection-internals.md) · [Index](../../README.md) · [17 · System.Threading.Channels](../03-concurrency/17-system-threading-channels.md) →
