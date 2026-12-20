namespace Lesson02.DI.Playground.Coffee;

// Một implementation khác của cùng hợp đồng.
// Nhờ có ICoffeeMachine, Barista dùng được cả máy này mà không cần sửa gì.
public sealed class SimulatedCoffeeMachine : ICoffeeMachine
{
    public SimulatedCoffeeMachine()
    {
        Console.WriteLine("      [tạo] SimulatedCoffeeMachine (máy giả lập)");
    }

    public string Brew()
    {
        return "Cà phê giả lập (không cần máy thật)";
    }
}
