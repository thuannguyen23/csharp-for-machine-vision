namespace Lesson02.DI.Playground.Coffee;

public sealed class Barista
{
    private readonly ICoffeeMachine _machine;

    // Barista KHÔNG tự new máy.
    // Nó nhận máy từ bên ngoài qua constructor -> đây chính là "injection".
    public Barista(ICoffeeMachine machine)
    {
        _machine = machine;
        Console.WriteLine("      [tạo] Barista (nhận máy qua constructor)");
    }

    public void MakeCoffee()
    {
        Console.WriteLine("      Barista đang pha...");
        Console.WriteLine("      " + _machine.Brew());
    }
}
