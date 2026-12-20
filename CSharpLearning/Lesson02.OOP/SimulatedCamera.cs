namespace Lesson02.OOP;

public sealed class SimulatedCamera : Camera
{
    public SimulatedCamera(string name)
        : base(name)
    {
    }

    public override void Capture()
    {
        if (!IsConnected)
        {
            throw new InvalidOperationException(
                "Camera is not connected."
            );
        }

        Console.WriteLine(
            $"{Name}: Generating simulated image..."
        );
    }
}