# Advanced C# & .NET engineering

41 short lessons. Start with [01 · Task schedulers](modules/01-async/01-task-schedulers.md) or pick a problem below.

## Run one lesson

Use a .NET 10 or 11 SDK with the .NET 10 and ASP.NET Core 10 runtimes. From the repo root, run

```sh
dotnet restore Labs --source https://api.nuget.org/v3/index.json
dotnet run --project Labs -c Release --no-restore -- 01
```

Replace `01` with any lesson number. Use `all` for the 40 quick demos. Run `16` separately for the benchmark, which can take several minutes.

## A small study loop

1. Read the problem and predict the output.
2. Run the example. Open its linked C# file and try the suggested change.
3. Follow the source question. Explain when you would choose the technique.
4. Mark the lesson complete below.

**Compatibility** compares the concept on .NET Framework 4.8 with the lab on .NET 10. The project targets .NET 10 only. For older apps, choose package releases that include a compatible target such as [.NET Standard 2.0](https://learn.microsoft.com/en-us/dotnet/standard/net-standard). Newer syntax may need a newer compiler.

[Quick glossary with examples](Glossary.md) · [Source browser](https://source.dot.net/) · [.NET engineering blog](https://devblogs.microsoft.com/dotnet/)

## 1. Advanced asynchronous programming

Where does work run, and how does it stop?

- [ ] [01 · Task schedulers](modules/01-async/01-task-schedulers.md)
- [ ] [02 · Synchronization contexts](modules/01-async/02-synchronization-contexts.md)
- [ ] [03 · `TaskCompletionSource<T>`](modules/01-async/03-taskcompletionsource.md)
- [ ] [04 · `ValueTask<T>`](modules/01-async/04-valuetask.md)
- [ ] [05 · `IAsyncEnumerable<T>`](modules/01-async/05-iasyncenumerable.md)
- [ ] [06 · Cooperative cancellation](modules/01-async/06-cooperative-cancellation.md)
- [ ] [07 · ConfigureAwait](modules/01-async/07-configureawait.md)
- [ ] [08 · Async synchronization primitives](modules/01-async/08-async-synchronization-primitives.md)

## 2. Memory and performance

When can you borrow data instead of copying it?

- [ ] [09 · `Span<T>` and `Memory<T>`](modules/02-memory/09-span-and-memory.md)
- [ ] [10 · `ArrayPool<T>` and `MemoryPool<T>`](modules/02-memory/10-arraypool-and-memorypool.md)
- [ ] [11 · `ReadOnlySequence<T>`](modules/02-memory/11-readonlysequence.md)
- [ ] [12 · `SequenceReader<T>`](modules/02-memory/12-sequencereader.md)
- [ ] [13 · `IBufferWriter<T>`](modules/02-memory/13-ibufferwriter.md)
- [ ] [14 · ref struct](modules/02-memory/14-ref-struct.md)
- [ ] [15 · Garbage collection internals](modules/02-memory/15-garbage-collection-internals.md)
- [ ] [16 · BenchmarkDotNet](modules/02-memory/16-benchmarkdotnet.md)

## 3. Concurrent architecture

What happens when work overlaps or queues fill up?

- [ ] [17 · System.Threading.Channels](modules/03-concurrency/17-system-threading-channels.md)
- [ ] [18 · System.IO.Pipelines](modules/03-concurrency/18-system-io-pipelines.md)
- [ ] [19 · TPL Dataflow](modules/03-concurrency/19-tpl-dataflow.md)
- [ ] [20 · Backpressure](modules/03-concurrency/20-backpressure.md)
- [ ] [21 · Actor model](modules/03-concurrency/21-actor-model.md)
- [ ] [22 · Lock-free programming](modules/03-concurrency/22-lock-free-programming.md)
- [ ] [23 · Memory barriers](modules/03-concurrency/23-memory-barriers.md)
- [ ] [24 · Immutable snapshots](modules/03-concurrency/24-immutable-snapshots.md)

## 4. Framework and library design

Who creates, wraps, shares and closes each object?

- [ ] [25 · Options pattern](modules/04-design/25-options-pattern.md)
- [ ] [26 · Factory abstractions](modules/04-design/26-factory-abstractions.md)
- [ ] [27 · Middleware pattern](modules/04-design/27-middleware-pattern.md)
- [ ] [28 · Decorator pattern](modules/04-design/28-decorator-pattern.md)
- [ ] [29 · Dependency injection lifetimes](modules/04-design/29-dependency-injection-lifetimes.md)
- [ ] [30 · Resource ownership](modules/04-design/30-resource-ownership.md)
- [ ] [31 · Hosted services](modules/04-design/31-hosted-services.md)
- [ ] [32 · API design and versioning](modules/04-design/32-api-design-and-versioning.md)

## 5. Reliability and observability

How do you handle failures and see what happened?

- [ ] [33 · Circuit breakers](modules/05-reliability/33-circuit-breakers.md)
- [ ] [34 · Exponential backoff and jitter](modules/05-reliability/34-exponential-backoff-and-jitter.md)
- [ ] [35 · Bulkhead isolation](modules/05-reliability/35-bulkhead-isolation.md)
- [ ] [36 · Idempotency](modules/05-reliability/36-idempotency.md)
- [ ] [37 · Connection multiplexing](modules/05-reliability/37-connection-multiplexing.md)
- [ ] [38 · Structured logging](modules/05-reliability/38-structured-logging.md)
- [ ] [39 · Distributed tracing](modules/05-reliability/39-distributed-tracing.md)
- [ ] [40 · OpenTelemetry](modules/05-reliability/40-opentelemetry.md)
- [ ] [41 · Source generators](modules/05-reliability/41-source-generators.md)

## Explore further

- [dotnet/runtime](https://github.com/dotnet/runtime) and [ASP.NET Core](https://github.com/dotnet/aspnetcore) for framework code.
- [Bedrock Framework](https://github.com/davidfowl/BedrockFramework) and [StackExchange.Redis](https://github.com/StackExchange/StackExchange.Redis) for connections and buffers.
- [Polly](https://github.com/App-vNext/Polly) for failure handling.
