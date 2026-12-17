namespace Lesson02.OOP;

public class GigECamera : Camera
{
    public GigECamera(string name)
        : base(name)
    {
    }

    public override void Capture()
    {
        Console.WriteLine(
            $"{Name}: Capturing via Ethernet"
        );
    }
}