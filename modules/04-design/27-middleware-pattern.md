[Roadmap](../../README.md) / Phase 4 · Framework and library design

# 27 · Middleware pattern

**Problem** · Many requests need the same steps before and after processing.

**How it works** · Each step decides whether to call the next. Code after await runs as control returns.

**[In plain English](../../Glossary.md)** · Middleware is a link in a chain. Short-circuit means ending the chain early.

**Tradeoff** · Order shared behavior once. A misplaced step can skip important work.

## Try it

[Open the runnable example](../../Labs/27-middleware-pattern.cs)

```csharp
static async Task Around(Func<Task> next)
{
    Console.WriteLine("before");
    await next();
    Console.WriteLine("after");
}
await Around(() =>
{
    Console.WriteLine("request");
    return Task.CompletedTask;
});
```

```sh
dotnet run --project Labs -c Release --no-restore -- 27
```

**Expect** · before → request → after

**Change one thing** · Return before calling next. Only before appears. Use finally for mandatory cleanup.

## Read the source

[aspnetcore / ApplicationBuilder.cs](https://github.com/dotnet/aspnetcore/blob/v10.0.0/src/Http/Http/src/Builder/ApplicationBuilder.cs) · Find Build. Why are the steps assembled in reverse order?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Pattern works directly. Classic web apps can use OWIN middleware

Related lesson · [28 · Decorator pattern](../04-design/28-decorator-pattern.md)

---

← [26 · Factory abstractions](../04-design/26-factory-abstractions.md) · [Index](../../README.md) · [28 · Decorator pattern](../04-design/28-decorator-pattern.md) →
