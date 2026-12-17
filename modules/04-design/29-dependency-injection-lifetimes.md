[Roadmap](../../README.md) / Phase 4 · Framework and library design

# 29 · Dependency injection lifetimes

**Problem** · Should two requests share the same object?

**How it works** · A container creates dependencies for you. Transient gives a fresh instance. Scoped reuses one per group. Singleton shares one across the container.

**[In plain English](../../Glossary.md)** · A dependency is an object another object needs. A scope groups work, often one request. Lifetime controls reuse.

**Tradeoff** · Match lifetime to state. A singleton holding a scoped object can leak request data across users.

## Try it

[Open the runnable example](../../Labs/29-dependency-injection-lifetimes.cs) · [Service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)

```csharp
var services = new ServiceCollection();
services.AddTransient<Fresh>();
services.AddScoped<PerRequest>();
services.AddSingleton<Shared>();
using var root = services.BuildServiceProvider();
using var a = root.CreateScope();
using var b = root.CreateScope();
void Check<T>() where T : class
{
    var first = a.ServiceProvider.GetRequiredService<T>();
    Console.WriteLine($"{first == a.ServiceProvider.GetRequiredService<T>()} " +
                      $"{first == b.ServiceProvider.GetRequiredService<T>()}");
}
Check<Fresh>();
Check<PerRequest>();
Check<Shared>();
```

<details>
<summary>Show the supporting C# types</summary>

```csharp
sealed class Fresh { }
sealed class PerRequest { }
sealed class Shared { }
```

</details>

```sh
dotnet run --project Labs -c Release --no-restore -- 29
```

**Expect** · Same scope then other scope, respectively. False False → True False → True True

**Change one thing** · Resolve twice from b as well. Which type is always new?

## Read the source

[runtime / CallSiteRuntimeResolver.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/Microsoft.Extensions.DependencyInjection/src/ServiceLookup/CallSiteRuntimeResolver.cs) · Compare VisitRootCache with VisitScopeCache. Where is each instance kept?

- **.NET 10** · ASP.NET Core shared framework
- **.NET Framework 4.8** · Microsoft.Extensions.DependencyInjection package

Related lesson · [31 · Hosted services](../04-design/31-hosted-services.md)

---

← [28 · Decorator pattern](../04-design/28-decorator-pattern.md) · [Index](../../README.md) · [30 · Resource ownership](../04-design/30-resource-ownership.md) →
