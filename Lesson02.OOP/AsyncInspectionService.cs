namespace Lesson02.OOP;

public sealed class AsyncInspectionService
{
    public event Action<int, bool>? ProductInspected;
    
    public int TotalCount { get; private set; }
    public int OkCount { get; private set; }
    public int NgCount => TotalCount - OkCount;

    public async Task RunAsync(
        CancellationToken token)
    {
        while (true)
        {
            token.ThrowIfCancellationRequested();

            await Task.Delay(1000, token);

            token.ThrowIfCancellationRequested();

            TotalCount++;
            
            bool isPassed = Random.Shared.Next(2) == 0;
            if (isPassed)
            {
                OkCount++;
            } 

            ProductInspected?.Invoke(TotalCount, isPassed);
        }
    }
}