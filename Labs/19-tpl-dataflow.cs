using System.Threading.Tasks.Dataflow;

internal static class Lab19
{
    public static async Task Run()
    {
        var doubleIt = new TransformBlock<int, int>(n => n * 2);
        var show = new ActionBlock<int>(n => Console.WriteLine(n));
        doubleIt.LinkTo(show, new DataflowLinkOptions { PropagateCompletion = true });
        await doubleIt.SendAsync(4);
        doubleIt.Complete();
        await show.Completion;
    }
}
