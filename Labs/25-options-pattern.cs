using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

internal static class Lab25
{
    public static Task Run()
    {
        var services = new ServiceCollection();
        services.Configure<MailOptions>(o => o.Port = 2525);
        using var app = services.BuildServiceProvider();
        var mail = app.GetRequiredService<IOptions<MailOptions>>();
        Console.WriteLine(mail.Value.Port);
        return Task.CompletedTask;
    }
}

sealed class MailOptions
{
    public int Port { get; set; } = 25;
}
