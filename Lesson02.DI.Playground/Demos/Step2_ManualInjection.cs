using Lesson02.DI.Playground.Coffee;

namespace Lesson02.DI.Playground.Demos;

// ============================================================
// BƯỚC 2 - DI THỦ CÔNG (KHÔNG CONTAINER)
//
// Barista nhận ICoffeeMachine qua constructor.
// "Ai đó" (Program.cs) quyết định truyền máy nào.
//
// Đây đã là DI hoàn chỉnh. Container chỉ tự động hoá phần này.
// ============================================================
public static class Step2_ManualInjection
{
    public static void Run()
    {
        Console.WriteLine("BƯỚC 2: DI thủ công - tự tay lắp ráp");

        Console.WriteLine("   -- Dùng máy thật --");
        ICoffeeMachine realMachine = new CoffeeMachine();
        var barista1 = new Barista(realMachine);   // tiêm máy thật vào Barista
        var shop1 = new CoffeeShop(barista1);      // tiêm Barista vào cửa hàng
        shop1.Open();

        Console.WriteLine();
        Console.WriteLine("   -- Đổi sang máy giả lập: chỉ đổi 1 dòng --");
        ICoffeeMachine fakeMachine = new SimulatedCoffeeMachine();
        var barista2 = new Barista(fakeMachine);   // cùng Barista, máy khác
        var shop2 = new CoffeeShop(barista2);
        shop2.Open();

        Console.WriteLine();
        Console.WriteLine("      => Barista không hề đổi.");
        Console.WriteLine("      => Chỉ nơi lắp ráp (Program) đổi máy.");
    }
}
