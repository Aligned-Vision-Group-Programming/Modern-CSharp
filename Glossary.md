[Back to the roadmap](README.md)

# Quick glossary

Each lesson explains its main terms. These words come up across lessons.

## Running code

| Term | Plain English | Example |
| --- | --- | --- |
| Thread | One path of execution | A window’s thread handles clicks. |
| Task | A handle to work or a future result | `Task<int>` can deliver a count later. |
| Async | A method can pause while it waits | A download waits for data while the window responds. |
| Await | Continue when the result is ready | `await Task.Delay(50)` pauses for about 50 milliseconds. |
| Continuation | The part that resumes after a pause | In `await Save(); ShowDone();`, the next step is `ShowDone()`. |
| Callback | A function given to other code to call | A button runs your click handler. |
| Concurrent | Work overlaps in time | Two downloads are in progress. |
| Parallel | Work runs at the same instant | Two processor cores resize different photos. |
| Blocking | A thread is stuck waiting | `Thread.Sleep(50)` occupies a thread for 50 milliseconds. |
| Deadlock | Each side needs the other to proceed | A window waits for a task that needs the window thread. |
| Queue | A line of waiting work | A printer takes the next job. |
| Drain | Finish handling what was queued | Process the last two orders after closing the shop. |
| Race | Timing changes the answer | Two buyers both see the last ticket. |
| Lock | A rule allowing one caller at a time | One thread edits a list while others wait. |
| Atomic | Others cannot observe half a change | `Interlocked.Increment` updates a counter in one operation. |
| Cancellation | A request to stop | Cancel a long download when its window closes. |

## Data and memory

| Term | Plain English | Example |
| --- | --- | --- |
| Allocation | Reserve storage | `new byte[100]` creates a 100-byte array plus bookkeeping. |
| Buffer | Space for data in transit | Hold incoming bytes before reading a line. |
| Capacity | How much fits | An 8-byte buffer may hold just 2 useful bytes. |
| Reference | A way to reach an object | After `b = a` for an array, both names reach the same array. |
| View | Access to data stored elsewhere | A span over the first five letters avoids copying them. |
| Offset | Distance from the start | Offset 2 in ABC points to C. |
| Mutable | Can change in place | Updating an array element changes the array. |
| Immutable | Cannot change in place | Uppercasing a string leaves the original intact. |
| Garbage collection | Reclaiming memory no longer reachable by the program | An unused temporary array can be reclaimed. |
| UTF-8 | Rules for representing text as bytes | `"OK"u8` contains two bytes. |
| Stream | Data read or written in order | Write a report to a file or a memory stream. |

## Building and operating software

| Term | Plain English | Example |
| --- | --- | --- |
| SDK | Tools for building software | The .NET SDK provides `dotnet build`. |
| Runtime | Software that runs your compiled code | .NET 10 runs the labs. |
| Compiler | Translates source code into a runnable form | A C# compiler checks types before the program starts. |
| NuGet package | A reusable bundle of .NET code | BenchmarkDotNet adds measurement tools. |
| Interface | A list of operations a type promises to support | `IDisposable` promises a `Dispose()` method. |
| Generic type | A type with a slot for another type | In `Task<int>`, the result type is `int`. |
| Dependency | Something a component needs | A report writer needs output storage. |
| Dependency injection | Supplying that need from outside | Pass a stream to the report writer. |
| Container | Code that builds and supplies dependencies | A service provider creates a logger on request. |
| State | Data remembered between steps | A circuit breaker remembers how many calls failed. |
| Cache | A saved result for reuse | Keep the last settings object for the next request. |
| Retry | Try a failed operation again | Repeat a read after a brief connection loss. |
| Protocol | Shared rules for messages | A client and server agree that each line ends with a newline. |
| ID | A value identifying one thing | Request 42 can be matched to reply 42. |
| Trace | Connected steps of one operation | Checkout calls stock and payment services. |
| Span in tracing | One timed part of a trace | A stock check takes 12 ms. |
| Tag | A named detail attached to a measurement | `items=3` records the order size. |
