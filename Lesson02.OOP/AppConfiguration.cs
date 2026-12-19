namespace Lesson02.OOP;

public static class AppConfiguration
{
    public static string EnvironmentName { get; }

    static AppConfiguration()
    {
        EnvironmentName = "Development";

        Console.WriteLine("Configuration initialized");
    }
}