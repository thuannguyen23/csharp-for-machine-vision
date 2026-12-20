using System.Text;
using Lesson02.DI.OrderApp.Data;
using Lesson02.DI.OrderApp.Infrastructure;
using Lesson02.DI.OrderApp.Services;
using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = Encoding.UTF8;

RunScenario("KỊCH BẢN 1: OrderDbContext = SCOPED (đúng)", ServiceLifetime.Scoped);
Console.WriteLine();
RunScenario("KỊCH BẢN 2: OrderDbContext = TRANSIENT (sai)", ServiceLifetime.Transient);

Console.WriteLine();
Console.WriteLine(new string('=', 62));
Console.WriteLine("KẾT LUẬN");
Console.WriteLine(new string('=', 62));
Console.WriteLine("Repository và InvoiceService phải dùng CHUNG một DbContext");
Console.WriteLine("trong cùng một đơn hàng. Đó là lý do Scoped tồn tại.");
Console.WriteLine("Trong web: 1 HTTP request = 1 scope (ASP.NET Core tự tạo).");

static void RunScenario(string title, ServiceLifetime dbLifetime)
{
    Console.WriteLine(new string('=', 62));
    Console.WriteLine("  " + title);
    Console.WriteLine(new string('=', 62));

    var services = new ServiceCollection();

    // SINGLETON: cấu hình dùng chung cho cả app.
    services.AddSingleton<AppConfig>();

    // SCOPED hay TRANSIENT? Đây là biến cần thí nghiệm.
    if (dbLifetime == ServiceLifetime.Scoped)
    {
        services.AddScoped<OrderDbContext>();
    }
    else
    {
        services.AddTransient<OrderDbContext>();
    }

    // Các service nghiệp vụ: mỗi đơn hàng một bộ.
    services.AddScoped<OrderRepository>();
    services.AddScoped<InvoiceService>();
    services.AddScoped<OrderService>();

    // TRANSIENT: gửi email không cần dùng chung.
    services.AddTransient<EmailSender>();

    using var provider = services.BuildServiceProvider(
        new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

    var config = provider.GetRequiredService<AppConfig>();
    Console.WriteLine($"   AppConfig #{config.ShortId}: {config.StoreName}, thuế {config.TaxRate:P0}");
    Console.WriteLine("   (Singleton: 1 bản cho mỗi provider)");
    Console.WriteLine();

    // Mỗi đơn hàng = 1 scope, giống mỗi HTTP request trong web.
    PlaceOrderInNewScope(provider, 1, "Cà phê sữa", 2, 35_000);
    PlaceOrderInNewScope(provider, 2, "Bánh mì", 1, 25_000);
}

static void PlaceOrderInNewScope(
    IServiceProvider provider,
    int orderId,
    string product,
    int quantity,
    decimal unitPrice)
{
    Console.WriteLine($"   --- ĐƠN #{orderId}: mở scope mới ---");

    using var scope = provider.CreateScope();

    var orderService = scope.ServiceProvider.GetRequiredService<OrderService>();
    orderService.PlaceOrder(orderId, product, quantity, unitPrice);

    // Xin EmailSender 2 lần trong cùng scope: Transient luôn tạo object mới.
    var email1 = scope.ServiceProvider.GetRequiredService<EmailSender>();
    var email2 = scope.ServiceProvider.GetRequiredService<EmailSender>();
    Console.WriteLine(
        $"      [Email] xin 2 lần trong cùng scope: #{email1.ShortId} / #{email2.ShortId} " +
        $"-> {(email1.Id == email2.Id ? "GIỐNG" : "KHÁC (Transient)")}");

    Console.WriteLine($"   --- ĐƠN #{orderId}: đóng scope ---");
}
