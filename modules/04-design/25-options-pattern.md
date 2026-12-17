[Roadmap](../../README.md) / Phase 4 · Framework and library design

# 25 · Options pattern

**Problem** · Several services need the same related settings.

**How it works** · Group values in a type. Register its setup once. IOptions supplies that object to callers.

**[In plain English](../../Glossary.md)** · Options are a named bundle of settings. A default is used when nothing overrides it.

**Tradeoff** · Keeps settings together. IOptions caches a value. Use IOptionsMonitor for change notifications.

## Try it

[Open the runnable example](../../Labs/25-options-pattern.cs)

```csharp
var services = new ServiceCollection();
services.Configure<MailOptions>(o => o.Port = 2525);
using var app = services.BuildServiceProvider();
var mail = app.GetRequiredService<IOptions<MailOptions>>();
Console.WriteLine(mail.Value.Port);
```

<details>
<summary>Show the supporting C# type</summary>

```csharp
sealed class MailOptions
{
    public int Port { get; set; } = 25;
}
```

</details>

```sh
dotnet run --project Labs -c Release --no-restore -- 25
```

**Expect** · 2525

**Change one thing** · Register AddOptions<MailOptions>() instead of Configure. The default is 25.

## Read the source

[runtime / OptionsFactory.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/Microsoft.Extensions.Options/src/OptionsFactory.cs) · Find Create. Does validation run before or after configuration?

- **.NET 10** · ASP.NET Core shared framework
- **.NET Framework 4.8** · Microsoft.Extensions.Options and Microsoft.Extensions.DependencyInjection packages

Related lesson · [29 · Dependency injection lifetimes](../04-design/29-dependency-injection-lifetimes.md)

---

← [24 · Immutable snapshots](../03-concurrency/24-immutable-snapshots.md) · [Index](../../README.md) · [26 · Factory abstractions](../04-design/26-factory-abstractions.md) →
