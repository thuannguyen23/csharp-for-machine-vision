namespace Lesson02.DI.OrderApp.Services;

// ============================================================
// TRANSIENT
//
// Gửi email là việc độc lập, không cần dùng chung state.
// Mỗi lần xin là một object mới -> an toàn, không dính state.
// ============================================================
public sealed class EmailSender
{
    public Guid Id { get; } = Guid.NewGuid();

    public EmailSender()
    {
        Console.WriteLine($"      [tạo] EmailSender #{ShortId}");
    }

    public string ShortId => Id.ToString()[..8];

    public void Send(string to, string message)
    {
        Console.WriteLine($"      [Email #{ShortId}] gửi tới {to}: {message}");
    }
}
