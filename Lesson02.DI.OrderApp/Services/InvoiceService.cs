using Lesson02.DI.OrderApp.Data;
using Lesson02.DI.OrderApp.Infrastructure;

namespace Lesson02.DI.OrderApp.Services;

// SCOPED: phải nhìn thấy đúng dữ liệu mà OrderRepository vừa thêm.
// Nếu mỗi service có một DbContext riêng -> hóa đơn sẽ trống.
public sealed class InvoiceService
{
    private readonly OrderDbContext _db;
    private readonly AppConfig _config;

    public InvoiceService(OrderDbContext db, AppConfig config)
    {
        _db = db;
        _config = config;
        Console.WriteLine($"      [tạo] InvoiceService (dùng DbContext #{_db.ShortId})");
    }

    public void PrintInvoice()
    {
        Console.WriteLine($"      [Hóa đơn] DbContext #{_db.ShortId} nhìn thấy {_db.Orders.Count} đơn");

        if (_db.Orders.Count == 0)
        {
            Console.WriteLine("      [Hóa đơn] KHÔNG thấy đơn nào -> không thể tính tiền!");
            return;
        }

        decimal total = _db.Orders.Sum(o => o.Subtotal) * (1 + _config.TaxRate);
        Console.WriteLine($"      [Hóa đơn] Tổng tiền (đã thuế {_config.TaxRate:P0}): {total:N0} đ");
    }
}
