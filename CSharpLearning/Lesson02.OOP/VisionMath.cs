namespace Lesson02.OOP;

public static class VisionMath
{
    public static double PixelToMillimeter(
        int pixels,
        double scale)
    {
        return pixels * scale;
    }

    public static bool IsWithinTolerance(
        double value,
        double min,
        double max)
    {
        return value >= min && value <= max;
    }
}