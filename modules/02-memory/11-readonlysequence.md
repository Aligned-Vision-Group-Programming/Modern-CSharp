[Roadmap](../../README.md) / Phase 2 · Memory and performance

# 11 · `ReadOnlySequence<T>`

**Problem** · A message spans two network reads.

**How it works** · A sequence links pieces into one ordered view. Slice can cross their boundary.

**[In plain English](../../Glossary.md)** · A segment is one piece of the message. Read-only means you cannot edit through this view. The owner can still change the bytes.

**Tradeoff** · Avoid joining buffers. Keep every piece valid until reading ends.

## Try it

[Open the runnable example](../../Labs/11-readonlysequence.cs) · The two chunks hold `ab` and `cd`.

```csharp
var first = new Chunk("ab"u8.ToArray());
var last = first.Append("cd"u8.ToArray());
var message = new ReadOnlySequence<byte>(first, 0, last, 2);
Console.WriteLine(message.IsSingleSegment);
foreach (var part in message.Slice(1, 2))
    Console.Write(Encoding.UTF8.GetString(part.Span));
Console.WriteLine();
```

<details>
<summary>Show the supporting C# type</summary>

```csharp
sealed class Chunk : ReadOnlySequenceSegment<byte>
{
    public Chunk(byte[] bytes) => Memory = bytes;

    public Chunk Append(byte[] bytes)
    {
        var next = new Chunk(bytes) { RunningIndex = RunningIndex + Memory.Length };
        Next = next;
        return next;
    }
}
```

</details>

```sh
dotnet run --project Labs -c Release --no-restore -- 11
```

**Expect** · False → bc

**Change one thing** · Slice from 0 for 3 bytes. Expect abc. This example uses single-byte letters.

## Read the source

[runtime / ReadOnlySequence.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Memory/src/System/Buffers/ReadOnlySequence.cs) · Compare the single-segment and multi-segment paths in Slice.

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Memory package

Related lesson · [12 · `SequenceReader<T>`](../02-memory/12-sequencereader.md)

---

← [10 · `ArrayPool<T>` and `MemoryPool<T>`](../02-memory/10-arraypool-and-memorypool.md) · [Index](../../README.md) · [12 · `SequenceReader<T>`](../02-memory/12-sequencereader.md) →
