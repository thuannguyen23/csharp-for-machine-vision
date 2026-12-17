namespace Lesson02.OOP;

public class Camera
{
    public string Name { get; }

    public Camera(string name)
    {
        Name = name;
    }

    public virtual void Capture()
    {
        Console.WriteLine("Base camera capture");
    }
}