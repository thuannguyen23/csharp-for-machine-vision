using Lesson02.DI.OrderApp.Models;

namespace Lesson02.DI.OrderApp.Data;

// SCOPED: repository dùng chung DbContext với các service khác
// trong cùng một đơn hàng / cùng một request.
public sealed class OrderRepository
{
    private readonly OrderDbContext _db;

    public OrderRepository(OrderDbContext db)
    {
        _db = db;
        Console.WriteLine($"      [tạo] OrderRepository (dùng DbContext #{_db.ShortId})");
    }

    public void Add(Order order)
    {
        _db.Add(order);
    }
}
