namespace Lesson02.OOP;

public abstract class Camera : ICamera
{
    public string Name { get; }

    public bool IsConnected { get; private set; }

    protected Camera(string name)
    {
        Name = name;
    }

    public void Connect()
    {
        IsConnected = true;
    }

    public void Disconnect()
    {
        IsConnected = false;
    }

    public abstract void Capture();
}