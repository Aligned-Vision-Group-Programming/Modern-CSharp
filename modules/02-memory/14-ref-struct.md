[Roadmap](../../README.md) / Phase 2 · Memory and performance

# 14 · ref struct

**Problem** · A short-lived view must never outlive local storage.

**How it works** · The compiler restricts where a ref struct can escape. It can hold a Span.

**[In plain English](../../Glossary.md)** · The stack is temporary space for active calls. stackalloc borrows some until return.

**Tradeoff** · Safe temporary views. You cannot store one in an ordinary class field or carry it across await.

## Try it

[Open the runnable example](../../Labs/14-ref-struct.cs) · Header reads the first byte each time you ask for Kind.

```csharp
Span<byte> packet = stackalloc byte[] { 3, 9 };
var header = new Header(packet);
Console.WriteLine(header.Kind);
packet[0] = 5;
Console.WriteLine(header.Kind);
```

<details>
<summary>Show the supporting C# type</summary>

```csharp
readonly ref struct Header(ReadOnlySpan<byte> bytes)
{
    private readonly ReadOnlySpan<byte> _bytes = bytes;
    public byte Kind => _bytes[0];
}
```

</details>

```sh
dotnet run --project Labs -c Release --no-restore -- 14
```

**Expect** · 3 → 5

**Change one thing** · Try storing header in an object variable. The compiler rejects it.

## Read the source

[runtime / Span.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Span.cs) · Find the ref struct declaration. Which field points into the original data?

- **.NET 10** · Built in
- **.NET Framework 4.8** · C# 7.2+ and System.Memory for Span. Use a recent compiler for this sample

Related lesson · [09 · `Span<T>` and `Memory<T>`](../02-memory/09-span-and-memory.md)

---

← [13 · `IBufferWriter<T>`](../02-memory/13-ibufferwriter.md) · [Index](../../README.md) · [15 · Garbage collection internals](../02-memory/15-garbage-collection-internals.md) →
