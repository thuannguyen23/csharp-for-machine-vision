using Lesson02.DI.Cameras;

namespace Lesson02.DI.Services;

public sealed class InspectionService
{
    private readonly ICamera _camera;

    public InspectionService(ICamera camera)
    {
        _camera = camera;
    }

    public void Inspect()
    {
        string image = _camera.Capture();

        Console.WriteLine($"Inspecting: {image}");
    }
}
