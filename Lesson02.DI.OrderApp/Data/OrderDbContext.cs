using Lesson02.DI.OrderApp.Models;

namespace Lesson02.DI.OrderApp.Data;

// ============================================================
// SCOPED (giống DbContext của EF Core)
//
// Một "unit of work": giữ các thay đổi trong bộ nhớ.
// Mỗi đơn hàng (hoặc mỗi HTTP request) phải có MỘT cái riêng.
// Các service trong cùng đơn phải dùng CHUNG cái này.
// ============================================================
public sealed class OrderDbContext : IDisposable
{
    private readonly List<Order> _orders = new();

    public Guid Id { get; } = Guid.NewGuid();
    public IReadOnlyList<Order> Orders => _orders;

    public OrderDbContext()
    {
        Console.WriteLine($"      [tạo] OrderDbContext #{ShortId}");
    }

    public string ShortId => Id.ToString()[..8];

    public void Add(Order order)
    {
        _orders.Add(order);
        Console.WriteLine($"      [DbContext #{ShortId}] đã thêm đơn #{order.Id}");
    }

    public void Dispose()
    {
        Console.WriteLine($"      [dispose] OrderDbContext #{ShortId} (hết scope)");
    }
}
