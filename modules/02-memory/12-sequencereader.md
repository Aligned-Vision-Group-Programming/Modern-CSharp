[Roadmap](../../README.md) / Phase 2 · Memory and performance

# 12 · `SequenceReader<T>`

**Problem** · A field ends at a comma that might arrive later.

**How it works** · The reader tracks a position across pieces. TryReadTo advances past a found separator by default.

**[In plain English](../../Glossary.md)** · A delimiter is a marker separating fields.

**Tradeoff** · Read without stitching pieces together. Check success before using the field.

## Try it

[Open the runnable example](../../Labs/12-sequencereader.cs)

```csharp
var input = new ReadOnlySequence<byte>("red,blue"u8.ToArray());
var reader = new SequenceReader<byte>(input);
if (reader.TryReadTo(out ReadOnlySequence<byte> field, (byte)','))
    Console.WriteLine(Encoding.UTF8.GetString(field.FirstSpan));
Console.WriteLine(reader.Remaining);
```

```sh
dotnet run --project Labs -c Release --no-restore -- 12
```

**Expect** · red → 4

**Change one thing** · Remove the comma. All 7 bytes remain. FirstSpan here assumes one piece.

## Read the source

[runtime / SequenceReader.Search.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Memory/src/System/Buffers/SequenceReader.Search.cs) · Find where a failed search restores the starting position.

- **.NET 10** · Built in
- **.NET Framework 4.8** · SequenceReader requires .NET Standard 2.1 or modern .NET. On Framework, walk sequence segments manually

Related lesson · [11 · `ReadOnlySequence<T>`](../02-memory/11-readonlysequence.md)

---

← [11 · `ReadOnlySequence<T>`](../02-memory/11-readonlysequence.md) · [Index](../../README.md) · [13 · `IBufferWriter<T>`](../02-memory/13-ibufferwriter.md) →
