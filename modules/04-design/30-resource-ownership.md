[Roadmap](../../README.md) / Phase 4 · Framework and library design

# 30 · Resource ownership

**Problem** · A helper finishes writing but its caller still needs the stream.

**How it works** · The creator owns the stream here. Disposing the writer flushes text. leaveOpen preserves the borrowed stream.

**[In plain English](../../Glossary.md)** · Dispose means release resources now. Flush means send buffered data onward.

**Tradeoff** · Explicit ownership avoids early closes. The owner must still dispose the stream.

## Try it

[Open the runnable example](../../Labs/30-resource-ownership.cs)

```csharp
using var stream = new MemoryStream();
using (var writer = new StreamWriter(stream, new UTF8Encoding(false),
                                     1024, leaveOpen: true))
    writer.Write("ok");
Console.WriteLine(stream.Length);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 30
```

**Expect** · 2

**Change one thing** · Change leaveOpen to false. Reading Length now throws ObjectDisposedException.

## Read the source

[runtime / StreamWriter.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/IO/StreamWriter.cs) · Follow Dispose. What controls whether the underlying stream closes?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [10 · `ArrayPool<T>` and `MemoryPool<T>`](../02-memory/10-arraypool-and-memorypool.md)

---

← [29 · Dependency injection lifetimes](../04-design/29-dependency-injection-lifetimes.md) · [Index](../../README.md) · [31 · Hosted services](../04-design/31-hosted-services.md) →
