namespace Lesson02.DI.Playground.Demos;

// ============================================================
// BƯỚC 1 - KHÔNG DÙNG DI
//
// Barista tự new CoffeeMachine bên trong.
// Hậu quả:
//   - Muốn đổi sang máy khác => phải sửa ruột Barista.
//   - Muốn test Barista => không thể thay máy giả.
// ============================================================
public static class Step1_TightCoupling
{
    public static void Run()
    {
        Console.WriteLine("BƯỚC 1: Không dùng DI (Barista tự new máy)");

        var barista = new Barista();
        barista.MakeCoffee();

        Console.WriteLine("      => Barista bị dính chặt vào CoffeeMachine.");
        Console.WriteLine("      => Muốn đổi máy, phải sửa code của Barista.");
    }

    // ---- Phiên bản "trước khi biết DI" ----
    private sealed class Barista
    {
        public void MakeCoffee()
        {
            // Tự tạo dependency bên trong. Không ai tiêm được máy khác.
            var machine = new CoffeeMachine();

            Console.WriteLine("      Barista đang pha...");
            Console.WriteLine("      " + machine.Brew());
        }
    }

    private sealed class CoffeeMachine
    {
        public string Brew()
        {
            return "Cà phê pha từ máy bị new bên trong Barista";
        }
    }
}
