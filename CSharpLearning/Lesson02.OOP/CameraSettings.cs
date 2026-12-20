namespace Lesson02.OOP;

public class CameraSettings
{
    public required string SerialNumber { get; init; }

    public int Width { get; init; } = 1920;

    public int Height { get; init; } = 1080;

    public int Exposure { get; init; } = 1000;

    public double Gain { get; init; } = 1.0;

    public string Resolution => $"{Width}x{Height}";
}