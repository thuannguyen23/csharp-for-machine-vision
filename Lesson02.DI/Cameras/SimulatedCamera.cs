namespace Lesson02.DI.Cameras;

public sealed class SimulatedCamera : ICamera
{
    public string Capture()
    {
        return "Simulated image";
    }
}
