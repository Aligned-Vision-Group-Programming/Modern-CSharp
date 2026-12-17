using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

internal static class Lab16
{
    public static Task Run()
    {
        BenchmarkRunner.Run<PrefixBench>();
        return Task.CompletedTask;
    }
}

[InProcess, MemoryDiagnoser]
public class PrefixBench
{
    private readonly string _text = "order-123";

    [Benchmark(Baseline = true)]
    public bool Copy() => _text.Substring(0, 5) == "order";

    [Benchmark]
    public bool View() => _text.AsSpan(0, 5).SequenceEqual("order");
}
