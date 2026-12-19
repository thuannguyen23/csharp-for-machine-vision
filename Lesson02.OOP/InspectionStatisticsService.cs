namespace Lesson02.OOP;

public sealed record GetAverageWithStandardDeviationResult(
    double Average,
    double StandardDeviation
);

public sealed class InspectionStatisticsService
{
    public int CountPassed(
        IEnumerable<InspectionResult> results)
    {
        return results.Count(r => r.IsPassed);
    }

    public int CountFailed(
        IEnumerable<InspectionResult> results)
    {
        return results.Count(r => !r.IsPassed);
    }

    public List<InspectionResult> GetFailedResults(
        IEnumerable<InspectionResult> results)
    {
        return results
            .Where(r => !r.IsPassed)
            .ToList();
    }

    public double GetPassRate(
        IEnumerable<InspectionResult> results)
    {
        var list = results.ToList();

        if (list.Count == 0)
        {
            return 0.0;
        }

        return (double)CountPassed(list) / list.Count;
    }

    public double? GetAverageWidth(
        IEnumerable<InspectionResult> results)
    {
        var widths = results.Select(r => r.Width).ToList();

        return widths.Count == 0
            ? null
            : widths.Average();
    }

    public List<InspectionResult> GetTopFailedResults(
        IEnumerable<InspectionResult> results)
    {
        return results
            .Where(r => !r.IsPassed)
            .OrderByDescending(r => r.Width)
            .Take(3)
            .ToList();
    }

    public GetAverageWithStandardDeviationResult GetAverageWithStandardDeviation(
        IEnumerable<InspectionResult> results)
    {
        var values = results.Select(r => r.Width).ToList();

        if (values.Count == 0)
        {
            return new GetAverageWithStandardDeviationResult(0, 0);
        }

        var average = values.Average();
        var standardDeviation = Math.Sqrt(values.Sum(v => Math.Pow(v - average, 2)) / values.Count);

        return new GetAverageWithStandardDeviationResult(average, standardDeviation);
    }
}
