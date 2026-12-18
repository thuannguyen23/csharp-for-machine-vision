namespace Lesson02.OOP;

public interface ICamera
{
    string Name { get; }

    bool IsConnected { get; }

    void Connect();

    void Disconnect();

    void Capture();
}