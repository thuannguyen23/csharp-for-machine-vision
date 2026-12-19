using Lesson02.OOP;

AsyncInspectionService service = new();

service.ProductInspected += (count, isPassed) =>
{
    Console.WriteLine(
        $"Inspected #{count}: {(isPassed ? "OK" : "NG")}"
    );
};

using CancellationTokenSource cts = new();

Console.WriteLine("Inspection started");

Task inspectionTask = service.RunAsync(cts.Token);

Console.WriteLine("Press ENTER to stop");

// CancelAfter(3000)
cts.CancelAfter(3000);

// Console.ReadLine();

// cts.Cancel();

try
{
    await inspectionTask;
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    Console.WriteLine("Inspection cancelled");
}
finally
{
    Console.WriteLine($"TotalCount: {service.TotalCount}");
    Console.WriteLine($"OkCount: {service.OkCount}");
    Console.WriteLine($"NgCount: {service.NgCount}");
    Console.WriteLine("Inspection stopped");
}

Console.WriteLine("Inspection stopped");