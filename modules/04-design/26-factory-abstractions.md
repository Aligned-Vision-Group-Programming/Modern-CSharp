[Roadmap](../../README.md) / Phase 4 · Framework and library design

# 26 · Factory abstractions

**Problem** · A report needs fresh output storage each time. Tests want easy access to it.

**How it works** · Pass a function that creates a stream. The report asks for one when needed.

**[In plain English](../../Glossary.md)** · A factory makes objects. An abstraction describes what callers can rely on.

**Tradeoff** · Swap storage without changing report code. Specify who closes each result.

## Try it

[Open the runnable example](../../Labs/26-factory-abstractions.cs)

```csharp
static long Report(Func<Stream> create)
{
    using Stream output = create();
    output.WriteByte(42);
    return output.Position;
}
Console.WriteLine(Report(() => new MemoryStream()));
```

```sh
dotnet run --project Labs -c Release --no-restore -- 26
```

**Expect** · 1

**Change one thing** · Write a second byte. Expect 2. This factory must return a writable stream that supports Position.

## Read the source

[runtime / DefaultHttpClientFactory.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/Microsoft.Extensions.Http/src/DefaultHttpClientFactory.cs) · Compare CreateClient with CreateHandler. Which part can be reused?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [30 · Resource ownership](../04-design/30-resource-ownership.md)

---

← [25 · Options pattern](../04-design/25-options-pattern.md) · [Index](../../README.md) · [27 · Middleware pattern](../04-design/27-middleware-pattern.md) →
