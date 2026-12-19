namespace Lesson02.OOP;

public sealed class FrameCapturedEventArgs(int frameId, string filePath) : EventArgs
{
    public int FrameId { get; } = frameId;

    public string FilePath { get; } = filePath;
}

public sealed class EventCamera
{
    private int _frameId;

    public event EventHandler<FrameCapturedEventArgs>? FrameCaptured;

    public void Capture()
    {
        _frameId++;

        FrameCaptured?.Invoke(
            this,
            new FrameCapturedEventArgs(_frameId, $"frame_{_frameId}.png")
        );
    }
}
