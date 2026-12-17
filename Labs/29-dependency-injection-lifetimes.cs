using Microsoft.Extensions.DependencyInjection;

internal static class Lab29
{
    public static Task Run()
    {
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
        return Task.CompletedTask;
    }
}

sealed class Fresh { }
sealed class PerRequest { }
sealed class Shared { }
