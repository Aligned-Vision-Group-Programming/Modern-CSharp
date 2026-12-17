[Roadmap](../../README.md) / Phase 3 · Concurrent architecture

# 18 · System.IO.Pipelines

**Problem** · A network message can arrive in several pieces.

**How it works** · A writer publishes bytes. A reader borrows them and calls AdvanceTo to release what it consumed.

**[In plain English](../../Glossary.md)** · Consumed means finished with. Examined means inspected, even if still needed.

**Tradeoff** · Reuse storage across reads. Holding bytes too long can stall the writer.

## Try it

[Open the runnable example](../../Labs/18-system-io-pipelines.cs) · [Pipelines guide](https://learn.microsoft.com/en-us/dotnet/standard/io/pipelines)

```csharp
var pipe = new Pipe();
await pipe.Writer.WriteAsync("hi"u8.ToArray());
await pipe.Writer.CompleteAsync();
while (true)
{
    var read = await pipe.Reader.ReadAsync();
    Console.WriteLine(read.Buffer.Length);
    pipe.Reader.AdvanceTo(read.Buffer.End);
    if (read.IsCompleted) break;
}
await pipe.Reader.CompleteAsync();
```

```sh
dotnet run --project Labs -c Release --no-restore -- 18
```

**Expect** · 2

**Change one thing** · Write a second small chunk before completion. Check the total bytes.

## Read the source

[runtime / Pipe.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.IO.Pipelines/src/System/IO/Pipelines/Pipe.cs) · Compare the consumed and examined positions in AdvanceReader.

- **.NET 10** · ASP.NET Core shared framework
- **.NET Framework 4.8** · System.IO.Pipelines package

Related lesson · [11 · `ReadOnlySequence<T>`](../02-memory/11-readonlysequence.md)

---

← [17 · System.Threading.Channels](../03-concurrency/17-system-threading-channels.md) · [Index](../../README.md) · [19 · TPL Dataflow](../03-concurrency/19-tpl-dataflow.md) →
