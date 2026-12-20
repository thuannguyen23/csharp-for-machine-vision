namespace Lesson02.DI.OrderApp.Infrastructure;

// ============================================================
// SINGLETON
//
// Cấu hình của cửa hàng: tên, thuế...
// Toàn app chỉ cần MỘT bản. Tạo nhiều bản cũng vô nghĩa.
// ============================================================
public sealed class AppConfig
{
    public Guid Id { get; } = Guid.NewGuid();

    public string StoreName => "Cà phê DI";
    public decimal TaxRate => 0.1m; // 10%

    public AppConfig()
    {
        Console.WriteLine($"      [tạo] AppConfig #{ShortId}");
    }

    public string ShortId => Id.ToString()[..8];
}
