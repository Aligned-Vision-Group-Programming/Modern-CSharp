[Roadmap](../../README.md) / Phase 4 · Framework and library design

# 32 · API design and versioning

**Problem** · Add a format choice without breaking callers built against the original method.

**How it works** · Keep the old method and forward it to a new overload with the old behavior.

**[In plain English](../../Glossary.md)** · API means the public calls others use. An overload shares a name but takes different inputs. A signature identifies the method by name and parameter types.

**Tradeoff** · Preserves existing compiled calls. Replacing the old method with an optional parameter changes its signature.

## Try it

[Open the runnable example](../../Labs/32-api-design-and-versioning.cs)

```csharp
Console.WriteLine(Labels.Format(7));
Console.WriteLine(Labels.Format(7, "D3"));
```

<details>
<summary>Show the supporting C# type</summary>

```csharp
static class Labels
{
    public static string Format(int value) => Format(value, "D");
    public static string Format(int value, string format) => value.ToString(format);
}
```

</details>

```sh
dotnet run --project Labs -c Release --no-restore -- 32
```

**Expect** · 7 → 007

**Change one thing** · Change only the new call to D4. Verify the original still prints 7.

## Read the source

[runtime / Stream.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/IO/Stream.cs) · Compare ReadAsync overloads. How does the newer memory-based method support older stream implementations?

- **.NET 10** · Built in
- **.NET Framework 4.8** · Built in. Check each public type against your oldest target

Related lesson · [26 · Factory abstractions](../04-design/26-factory-abstractions.md)

---

← [31 · Hosted services](../04-design/31-hosted-services.md) · [Index](../../README.md) · [33 · Circuit breakers](../05-reliability/33-circuit-breakers.md) →
