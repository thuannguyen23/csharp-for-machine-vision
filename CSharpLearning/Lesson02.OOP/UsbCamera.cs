namespace Lesson02.OOP;

public class UsbCamera : Camera
{
    public UsbCamera(string name)
        : base(name)
    {
    }

    public override void Capture()
    {
        Console.WriteLine(
            $"{Name}: Capturing via USB"
        );
    }
}