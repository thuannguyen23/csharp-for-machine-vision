using Lesson02.OOP;

public class FileCamera : ICamera
{
    public string Name { get; }

    public bool IsConnected { get; private set; }
    
    public string FilePath { get; }

    public FileCamera(string name, string filePath)
    {
        Name = name;
        FilePath = filePath;
    }

    public void Connect()
    {
        Console.WriteLine($"Connecting to camera {Name}...");
        IsConnected = true;
    }

    public void Disconnect()
    {
        Console.WriteLine($"Disconnecting from camera {Name}...");
        IsConnected = false;
    }

    public void Capture()
    {
        if (!IsConnected)
        {
            throw new InvalidOperationException("Camera is not connected.");
        }

        Console.WriteLine(FilePath);
    }
}