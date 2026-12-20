using Lesson02.DI.Playground.Coffee;
using Microsoft.Extensions.DependencyInjection;

namespace Lesson02.DI.Playground.Demos;

// ============================================================
// BƯỚC 3 - CONTAINER
//
// Thay vì tự new từng lớp, ta KHAI BÁO luật lắp ráp.
// Container đọc constructor và new hộ theo đúng thứ tự.
//
// GetRequiredService<CoffeeShop>() sẽ tự động:
//   cần Barista -> cần ICoffeeMachine -> new CoffeeMachine
//   -> new Barista(machine) -> new CoffeeShop(barista)
// ============================================================
public static class Step3_Container
{
    public static void Run()
    {
        Console.WriteLine("BƯỚC 3: Container - khai báo luật, container tự lắp");

        var services = new ServiceCollection();

        // Đây là 3 dòng "luật". Chưa có object nào được tạo ở bước này.
        services.AddTransient<ICoffeeMachine, CoffeeMachine>(); // xin ICoffeeMachine -> đưa CoffeeMachine
        services.AddTransient<Barista>();                       // xin Barista -> new Barista
        services.AddTransient<CoffeeShop>();                    // xin CoffeeShop -> new CoffeeShop

        using var provider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });

        Console.WriteLine("   Gọi provider.GetRequiredService<CoffeeShop>():");
        Console.WriteLine();

        var shop = provider.GetRequiredService<CoffeeShop>();
        shop.Open();

        Console.WriteLine();
        Console.WriteLine("      => Ba dòng [tạo] xuất hiện theo thứ tự:");
        Console.WriteLine("         CoffeeMachine -> Barista -> CoffeeShop.");
        Console.WriteLine("         Đó là container đi ngược constructor để lắp ráp.");
        Console.WriteLine("         Không có gì ma thuật: nó chỉ gọi new hộ bạn.");
    }
}
