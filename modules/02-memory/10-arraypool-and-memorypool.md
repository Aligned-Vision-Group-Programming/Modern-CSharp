[Roadmap](../../README.md) / Phase 2 · Memory and performance

# 10 · `ArrayPool<T>` and `MemoryPool<T>`

**Problem** · Repeated downloads keep creating temporary arrays.

**How it works** · Rent storage. Return an array explicitly or dispose the owner of rented memory.

**[In plain English](../../Glossary.md)** · A pool keeps storage ready for reuse. Renting avoids allocating a new array every time.

**Tradeoff** · Reduces new allocations. Rented space may be larger than requested and contain old data. Stop using it on return.

## Try it

[Open the runnable example](../../Labs/10-arraypool-and-memorypool.cs)

```csharp
var pool = ArrayPool<byte>.Shared;
byte[] bytes = pool.Rent(4);
try
{
    using var owner = MemoryPool<byte>.Shared.Rent(4);
    bytes.AsSpan(0, 4).Fill(7);
    bytes.AsMemory(0, 4).CopyTo(owner.Memory);
    Console.WriteLine(owner.Memory.Span[3]);
}
finally
{
    pool.Return(bytes, clearArray: true);
}
```

```sh
dotnet run --project Labs -c Release --no-restore -- 10
```

**Expect** · 7

**Change one thing** · Print bytes.Length. Compare capacity with the four bytes in use.

## Read the source

[runtime / SharedArrayPool.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Buffers/SharedArrayPool.cs) · Look for how Rent groups similar sizes and Return handles clearing.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Buffers and System.Memory packages

Related lesson · [13 · `IBufferWriter<T>`](../02-memory/13-ibufferwriter.md)

---

← [09 · `Span<T>` and `Memory<T>`](../02-memory/09-span-and-memory.md) · [Index](../../README.md) · [11 · `ReadOnlySequence<T>`](../02-memory/11-readonlysequence.md) →
