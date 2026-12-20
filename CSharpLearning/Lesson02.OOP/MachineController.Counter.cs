namespace Lesson02.OOP;

public partial class MachineController
{
    public int TotalProducts { get; private set; }

    public void ProcessProduct()
    {
        if (!IsRunning)
        {
            throw new InvalidOperationException(
                "Machine is not running."
            );
        }

        TotalProducts++;
    }
}