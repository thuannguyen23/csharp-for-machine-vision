# DI Playground

Mục tiêu: hiểu DI, container và lifetime bằng một app rất nhỏ, chạy được ngay.

## Chạy

```bash
dotnet run --project Lesson02.DI.Playground
```

Hoặc trong Rider: chọn project `Lesson02.DI.Playground` → Run.

## Bức tranh lớn

| Bước | File | Câu chuyện |
| --- | --- | --- |
| 1 | `Demos/Step1_TightCoupling.cs` | Barista tự `new` máy → dính chặt, khó đổi |
| 2 | `Demos/Step2_ManualInjection.cs` | Truyền máy vào constructor → đổi máy dễ, nhưng phải tự lắp |
| 3 | `Demos/Step3_Container.cs` | Khai báo luật, container tự `new` và tự lắp |
| 4 | `Demos/Step4_Lifetimes.cs` | Singleton / Transient / Scoped khác nhau thế nào |

## 3 câu cần nhớ

1. **DI** = đừng tự `new` thứ mình cần; nhận nó từ ngoài qua constructor.
2. **Container** = một cuốn sổ ghi "ai xin X thì đưa Y", rồi `new` hộ bạn.
3. **Lifetime** = quyết định *bao lâu* một object được sống và *có dùng chung* không.

## Lifetime

| Lifetime | Số instance | Sống bao lâu | Ví dụ |
| --- | --- | --- | --- |
| Singleton | 1 | đến khi app tắt | config, service dùng chung |
| Transient | mỗi lần xin 1 cái | ngắn, do bạn giữ | service nhẹ, không trạng thái |
| Scoped | 1 cho mỗi scope | hết scope thì bỏ | `DbContext` trong web (1 request = 1 scope) |

## Bài tập

1. Trong `Step3_Container.cs`, đổi `CoffeeMachine` thành `SimulatedCoffeeMachine`. Chỉ 1 dòng, `Barista` không đổi.
2. Xoá dòng `services.AddTransient<ICoffeeMachine, CoffeeMachine>();` rồi chạy lại. Đọc lỗi của `ValidateOnBuild`.
3. Trong `Step4_Lifetimes.cs`, đổi `AddSingleton<ISingletonStamp, Stamp>()` thành `AddTransient` và xem kết quả.
4. Thêm `Id` cho `Barista`, rồi đổi đăng ký của nó trong Step 3 sang `AddSingleton` / `AddTransient` để thấy khác nhau.
5. Tự viết `FakeCoffeeMachine` trả về "cà phê test" và dùng nó trong Step 2.
