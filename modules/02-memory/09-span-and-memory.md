[Roadmap](../../README.md) / Phase 2 · Memory and performance

# 09 · `Span<T>` and `Memory<T>`

**Problem** · Edit part of an array without copying it.

**How it works** · Both remember a region of existing storage. Memory can survive an await. Get its Span for immediate access.

**[In plain English](../../Glossary.md)** · A slice is a smaller view of the same data.

**Tradeoff** · Cheap edits also change the original. Keep the owner alive and the data valid.

## Try it

[Open the runnable example](../../Labs/09-span-and-memory.cs)

```csharp
int[] data = [1, 2, 3];
Memory<int> tail = data.AsMemory(1);
await Task.Yield();
Span<int> view = tail.Span;
view[0] = 8;
Console.WriteLine(string.Join(",", data));
```

```sh
dotnet run --project Labs -c Release --no-restore -- 09
```

**Expect** · 1,8,3

**Change one thing** · Slice at index 2. Expect 1,2,8.

## Read the source

[runtime / Memory.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Memory.cs) · Find the Span property and see where it applies the starting offset.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Memory package. This async syntax needs C# 13+

Related lesson · [14 · ref struct](../02-memory/14-ref-struct.md)

---

← [08 · Async synchronization primitives](../01-async/08-async-synchronization-primitives.md) · [Index](../../README.md) · [10 · `ArrayPool<T>` and `MemoryPool<T>`](../02-memory/10-arraypool-and-memorypool.md) →
