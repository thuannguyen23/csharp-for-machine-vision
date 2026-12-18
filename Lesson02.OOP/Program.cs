public class Camera
{
    public virtual void Capture()
    {
        Console.WriteLine("Checking camera status...");
    }
}

public class UsbCamera : Camera
{
    public override void Capture()
    {
        base.Capture();

        Console.WriteLine("Capturing via USB...");
    }
}

public class Program
{
    public static void Main()
    {
        Camera camera = new UsbCamera();
        camera.Capture();
    }
}