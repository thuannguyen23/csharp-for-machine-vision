namespace Lesson02.DI.Playground.Coffee;

public sealed class CoffeeShop
{
    private readonly Barista _barista;

    // Cửa hàng cũng không tự new Barista.
    // Nó nhận Barista từ bên ngoài.
    public CoffeeShop(Barista barista)
    {
        _barista = barista;
        Console.WriteLine("      [tạo] CoffeeShop (nhận Barista qua constructor)");
    }

    public void Open()
    {
        Console.WriteLine("      Cửa hàng mở cửa.");
        _barista.MakeCoffee();
    }
}
