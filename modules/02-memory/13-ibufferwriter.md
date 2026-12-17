[Roadmap](../../README.md) / Phase 2 · Memory and performance

# 13 · `IBufferWriter<T>`

**Problem** · A formatter needs space without knowing who stores the result.

**How it works** · GetSpan requests writable space. Advance reports how many elements you filled.

**[In plain English](../../Glossary.md)** · A buffer is temporary storage. The writer controls its capacity.

**Tradeoff** · Write directly to different destinations. Request fresh space after each Advance.

## Try it

[Open the runnable example](../../Labs/13-ibufferwriter.cs)

```csharp
var output = new ArrayBufferWriter<byte>();
IBufferWriter<byte> writer = output;
Span<byte> space = writer.GetSpan(8);
"OK"u8.CopyTo(space);
writer.Advance(2);
Console.WriteLine(Encoding.UTF8.GetString(output.WrittenSpan));
```

```sh
dotnet run --project Labs -c Release --no-restore -- 13
```

**Expect** · OK

**Change one thing** · Advance by 1. Only O counts as written.

## Read the source

[runtime / IBufferWriter.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Memory/src/System/Buffers/IBufferWriter.cs) · Read the contract for GetSpan. Can the next call return different storage?

- **.NET 10** · Built in
- **.NET Framework 4.8** · System.Memory package for the interface. Supply a compatible writer on Framework

Related lesson · [18 · System.IO.Pipelines](../03-concurrency/18-system-io-pipelines.md)

---

← [12 · `SequenceReader<T>`](../02-memory/12-sequencereader.md) · [Index](../../README.md) · [14 · ref struct](../02-memory/14-ref-struct.md) →
