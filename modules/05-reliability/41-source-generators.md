[Roadmap](../../README.md) / Phase 5 · Reliability and observability

# 41 · Source generators

**Problem** · Avoid hand-writing repetitive code for a fixed pattern.

**How it works** · During compilation a generator reads your declaration and adds C# to the build. GeneratedRegex supplies the partial method body.

**[In plain English](../../Glossary.md)** · Partial means pieces are combined by the compiler. A regular expression is a pattern for matching text.

**Tradeoff** · Move setup work to build time. Changing the fixed pattern requires rebuilding.

## Try it

[Open the runnable example](../../Labs/41-source-generators.cs) · The generated matcher accepts two uppercase ASCII letters followed by two digits.

```csharp
static partial class Codes
{
    [GeneratedRegex(@"\A[A-Z]{2}[0-9]{2}\z")]
    public static partial Regex Order();
}
```

```csharp
Console.WriteLine(Codes.Order().IsMatch("AB12"));
Console.WriteLine(Codes.Order().IsMatch("ab12"));
```

```sh
dotnet run --project Labs -c Release --no-restore -- 41
```

**Expect** · True → False

**Change one thing** · Change the letter range to `[A-Za-z]`. Rebuild and expect two matches.

## Read the source

[runtime / RegexGenerator.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Text.RegularExpressions/gen/RegexGenerator.cs) · Look for AddSource. What gets handed back to the compiler?

- **.NET 10** · Built-in generator
- **.NET Framework 4.8** · Generators can target Framework with a suitable compiler. GeneratedRegex requires .NET 7+

Related lesson · [38 · Structured logging](../05-reliability/38-structured-logging.md)

---

← [40 · OpenTelemetry](../05-reliability/40-opentelemetry.md) · [Index](../../README.md) · [Review your checklist](../../README.md) →
