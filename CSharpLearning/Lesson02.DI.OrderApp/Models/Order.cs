namespace Lesson02.DI.OrderApp.Models;

public sealed record Order(int Id, string Product, int Quantity, decimal UnitPrice)
{
    public decimal Subtotal => Quantity * UnitPrice;
}
