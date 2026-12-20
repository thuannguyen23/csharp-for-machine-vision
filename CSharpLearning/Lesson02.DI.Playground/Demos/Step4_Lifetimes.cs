using Lesson02.DI.Playground.Lifetimes;
using Microsoft.Extensions.DependencyInjection;

namespace Lesson02.DI.Playground.Demos;

// ============================================================
// BƯỚC 4 - LIFETIME
//
// Cùng một class Stamp, đăng ký 3 lần với 3 lifetime.
// Mỗi lần resolve, ta in ra Id để biết có phải cùng object không.
//
//   Singleton : tạo 1 lần, dùng chung mãi mãi
//   Transient : mỗi lần xin là một object mới
//   Scoped    : mỗi "phiên" (scope) một object, dùng chung trong phiên đó
// ============================================================
public static class Step4_Lifetimes
{
    public static void Run()
    {
        Console.WriteLine("BƯỚC 4: Singleton / Transient / Scoped");

        var services = new ServiceCollection();
        services.AddSingleton<ISingletonStamp, Stamp>();
        services.AddTransient<ITransientStamp, Stamp>();
        services.AddScoped<IScopedStamp, Stamp>();

        using var provider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });

        Console.WriteLine();
        Console.WriteLine("   -- Singleton: xin 2 lần --");
        var s1 = provider.GetRequiredService<ISingletonStamp>();
        var s2 = provider.GetRequiredService<ISingletonStamp>();
        PrintCompare(s1.Id, s2.Id);

        Console.WriteLine();
        Console.WriteLine("   -- Transient: xin 2 lần --");
        var t1 = provider.GetRequiredService<ITransientStamp>();
        var t2 = provider.GetRequiredService<ITransientStamp>();
        PrintCompare(t1.Id, t2.Id);

        Console.WriteLine();
        Console.WriteLine("   -- Scoped: 2 lần trong CÙNG một scope --");
        using var scopeA = provider.CreateScope();
        var a1 = scopeA.ServiceProvider.GetRequiredService<IScopedStamp>();
        var a2 = scopeA.ServiceProvider.GetRequiredService<IScopedStamp>();
        PrintCompare(a1.Id, a2.Id);

        Console.WriteLine();
        Console.WriteLine("   -- Scoped: 2 scope khác nhau --");
        using var scopeB = provider.CreateScope();
        var b1 = scopeB.ServiceProvider.GetRequiredService<IScopedStamp>();
        PrintCompare(a1.Id, b1.Id);

        Console.WriteLine();
        Console.WriteLine("   -- Scoped: resolve từ root (không có scope) --");
        try
        {
            provider.GetRequiredService<IScopedStamp>();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("      LỖI: " + ex.Message);
        }

        Console.WriteLine();
        Console.WriteLine("   -- Singleton: nằm trong 2 scope khác nhau vẫn là 1 --");
        var sa = scopeA.ServiceProvider.GetRequiredService<ISingletonStamp>();
        var sb = scopeB.ServiceProvider.GetRequiredService<ISingletonStamp>();
        PrintCompare(sa.Id, sb.Id);
    }

    private static void PrintCompare(Guid first, Guid second)
    {
        string a = first.ToString()[..8];
        string b = second.ToString()[..8];

        Console.WriteLine($"      lần 1: {a}");
        Console.WriteLine($"      lần 2: {b}");
        Console.WriteLine($"      => {(first == second ? "GIỐNG NHAU (cùng 1 object)" : "KHÁC NHAU (2 object khác)")}");
    }
}
