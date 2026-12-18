namespace Lesson02.OOP;

public class FileCamera : Camera
{
    public string FilePath { get; }

    public FileCamera(string name, string filePath)
        : base(name)
    {
        FilePath = filePath;
    }

    public override void Capture()
    {
        Console.WriteLine($"{Name}: Loading {FilePath}");
    }
}