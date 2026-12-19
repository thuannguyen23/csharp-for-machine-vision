using Lesson02.OOP;

List<InspectionResult> results = new()
{
    new("P001", new(100, 200), 4.00, true),
    new("P002", new(150, 200), 4.50, false),
    new("P003", new(200, 200), 3.95, true),
    new("P004", new(250, 200), 3.50, false),
    new("P005", new(300, 200), 4.05, true)
};

InspectionStatisticsService service = new();

Console.WriteLine(
    $"OK: {service.CountPassed(results)}"
);

Console.WriteLine(
    $"NG: {service.CountFailed(results)}"
);

var failed = service.GetFailedResults(results);

foreach (var result in failed)
{
    Console.WriteLine(result.ProductId);
}