namespace Lesson02.DI.Playground.Coffee;

public sealed class CoffeeMachine : ICoffeeMachine
{
    public CoffeeMachine()
    {
        Console.WriteLine("      [tạo] CoffeeMachine (máy thật)");
    }

    public string Brew()
    {
        return "Cà phê pha từ máy thật";
    }
}
