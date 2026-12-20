namespace Lesson02.OOP;

public partial class MachineController
{
    public string Name { get; }

    public bool IsRunning { get; private set; }

    public MachineController(string name)
    {
        Name = name;
    }
}