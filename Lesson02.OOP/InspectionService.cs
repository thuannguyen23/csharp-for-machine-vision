namespace Lesson02.OOP;

public class InspectionService
{
    private readonly ICamera _camera;

    public InspectionService(ICamera camera)
    {
        _camera = camera;
    }

    public void Inspect()
    {
        Console.WriteLine("Inspection started");

        _camera.Connect();

        try
        {
            _camera.Capture();

            Console.WriteLine("Inspection completed");
        }
        finally
        {
            _camera.Disconnect();
        }
    }
}