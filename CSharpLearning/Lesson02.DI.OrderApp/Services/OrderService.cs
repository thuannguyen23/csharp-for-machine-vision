using Lesson02.DI.OrderApp.Data;
using Lesson02.DI.OrderApp.Infrastructure;
using Lesson02.DI.OrderApp.Models;

namespace Lesson02.DI.OrderApp.Services;

// SCOPED: đại diện cho một đơn hàng đang được xử lý.
public sealed class OrderService
{
    private readonly OrderRepository _repository;
    private readonly InvoiceService _invoice;
    private readonly EmailSender _email;
    private readonly AppConfig _config;

    public OrderService(
        OrderRepository repository,
        InvoiceService invoice,
        EmailSender email,
        AppConfig config)
    {
        _repository = repository;
        _invoice = invoice;
        _email = email;
        _config = config;
        Console.WriteLine("      [tạo] OrderService");
    }

    public void PlaceOrder(int id, string product, int quantity, decimal unitPrice)
    {
        Console.WriteLine();
        Console.WriteLine($"   >>> Xử lý đơn #{id}: {quantity} x {product}");

        var order = new Order(id, product, quantity, unitPrice);

        // Bước 1: ghi đơn vào DbContext
        _repository.Add(order);

        // Bước 2: tính hóa đơn từ chính DbContext đó
        _invoice.PrintInvoice();

        // Bước 3: gửi email xác nhận
        _email.Send("khach@example.com", $"Đơn #{id} đã đặt tại {_config.StoreName}");
    }
}
