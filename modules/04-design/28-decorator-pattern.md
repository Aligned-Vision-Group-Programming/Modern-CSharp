[Roadmap](../../README.md) / Phase 4 · Framework and library design

# 28 · Decorator pattern

**Problem** · Add formatting to an existing greeting without changing it.

**How it works** · Wrap a function with another function of the same shape. Forward the call and adjust the result.

**[In plain English](../../Glossary.md)** · A decorator adds behavior while keeping the same way to call it.

**Tradeoff** · Stack small behaviors. Order changes the result and can complicate debugging.

## Try it

[Open the runnable example](../../Labs/28-decorator-pattern.cs)

```csharp
Func<string, string> greet = name => $"Hello {name}";
static Func<string, string> Excited(Func<string, string> inner) =>
    name => inner(name) + "!";
var friendly = Excited(greet);
Console.WriteLine(greet("Jo"));
Console.WriteLine(friendly("Jo"));
```

```sh
dotnet run --project Labs -c Release --no-restore -- 28
```

**Expect** · Hello Jo → Hello Jo!

**Change one thing** · Wrap friendly again. Expect two exclamation marks.

## Read the source

[runtime / GZipStream.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.IO.Compression/src/System/IO/Compression/GZipStream.cs) · Find how Write forwards to a wrapped stream while preserving the Stream contract.

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in

Related lesson · [27 · Middleware pattern](../04-design/27-middleware-pattern.md)

---

← [27 · Middleware pattern](../04-design/27-middleware-pattern.md) · [Index](../../README.md) · [29 · Dependency injection lifetimes](../04-design/29-dependency-injection-lifetimes.md) →
