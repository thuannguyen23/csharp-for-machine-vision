namespace Lesson02.OOP;

public partial class MachineController
{
    public void Start()
    {
        IsRunning = true;

        Console.WriteLine($"{Name} started");
    }

    public void Stop()
    {
        IsRunning = false;

        Console.WriteLine($"{Name} stopped");
    }
}