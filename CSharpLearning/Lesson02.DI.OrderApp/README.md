# OrderApp — Singleton / Transient / Scoped trong ứng dụng thật

Đây là một app đơn hàng thu nhỏ. Nó không in Guid cho vui: **lifetime sai sẽ làm hóa đơn ra 0 đồng.**

## Chạy

```bash
dotnet run --project Lesson02.DI.OrderApp
```

## Chuyện gì xảy ra?

Mỗi đơn hàng được xử lý trong một **scope** (giống 1 HTTP request):

1. `OrderRepository` ghi đơn vào `OrderDbContext`
2. `InvoiceService` đọc lại từ `OrderDbContext` để tính tiền

Điều kiện để đúng: **hai service phải dùng chung một `OrderDbContext`**.

| Kịch bản | Đăng ký | Kết quả |
| --- | --- | --- |
| 1 | `AddScoped<OrderDbContext>()` | Hóa đơn thấy 1 đơn → tính đúng tiền |
| 2 | `AddTransient<OrderDbContext>()` | Mỗi service một DbContext → hóa đơn thấy 0 đơn |

Đó chính là ý nghĩa thực tế của **Scoped**: một instance cho mỗi đơn vị công việc, dùng chung trong đơn vị đó, hết việc thì bỏ.

## Lifetime trong app này

| Thành phần | Lifetime | Vì sao |
| --- | --- | --- |
| `AppConfig` | Singleton | Cấu hình cửa hàng chỉ cần một bản |
| `OrderDbContext` | Scoped | Một unit of work cho mỗi đơn hàng |
| `OrderRepository` | Scoped | Phải dùng chung DbContext với `InvoiceService` |
| `InvoiceService` | Scoped | Cùng lý do |
| `OrderService` | Scoped | Đại diện cho một đơn hàng đang xử lý |
| `EmailSender` | Transient | Gửi email độc lập, không cần chia sẻ state |

## Liên hệ với thực tế

Trong ASP.NET Core + EF Core, cấu hình thật gần như y hệt:

```csharp
builder.Services.AddSingleton<AppConfig>();
builder.Services.AddScoped<AppDbContext>();   // DbContext luôn là Scoped
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddTransient<EmailSender>();
```

ASP.NET Core tự tạo một scope cho mỗi HTTP request và tự dispose khi request xong. Vì vậy trong web bạn hiếm khi phải gọi `CreateScope()` bằng tay.

## Bài tập

1. Đổi `OrderDbContext` sang `Singleton` trong `Program.cs`. Chạy lại: hai đơn hàng sẽ dùng chung DbContext, hóa đơn đơn 2 thấy cả đơn 1. Đây là lỗi rất nguy hiểm trong web.
2. Đổi `OrderRepository` sang `Transient` (giữ DbContext Scoped). Kết quả vẫn đúng, vì cả hai vẫn lấy DbContext từ cùng scope.
3. Đổi `EmailSender` sang `Singleton`. Quan sát: chỉ tạo một lần, dùng chung cho mọi đơn.
4. Thêm một service mới `ShippingService` (Scoped) cũng dùng `OrderDbContext`, rồi in ra xem nó có thấy đơn hàng không.
