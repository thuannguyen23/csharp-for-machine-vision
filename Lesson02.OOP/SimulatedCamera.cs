namespace Lesson02.OOP;

public class SimulatedCamera : Camera
{
    public SimulatedCamera(string name)
        : base(name)
    {
    }

    public override void Capture()
    {
        Console.WriteLine(
            $"{Name}: Generating simulated image"
        );
    }
}