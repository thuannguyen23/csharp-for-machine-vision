namespace Lesson02.DI.Playground.Lifetimes;

// Cùng MỘT class Stamp, nhưng được đăng ký 3 lần với 3 lifetime khác nhau.
// => Lifetime là thuộc tính của ĐĂNG KÝ, không phải của class.
public interface ISingletonStamp
{
    Guid Id { get; }
}

public interface ITransientStamp
{
    Guid Id { get; }
}

public interface IScopedStamp
{
    Guid Id { get; }
}

public sealed class Stamp : ISingletonStamp, ITransientStamp, IScopedStamp
{
    public Guid Id { get; } = Guid.NewGuid();

    public Stamp()
    {
        Console.WriteLine($"      [tạo] Stamp {ShortId}");
    }

    public string ShortId => Id.ToString()[..8];
}
