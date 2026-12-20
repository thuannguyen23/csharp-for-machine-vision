namespace Lesson02.DI.Playground.Coffee;

// "Hợp đồng": ai muốn pha cà phê thì phải làm được việc này.
// Barista chỉ biết hợp đồng này, không biết máy thật hay máy giả.
public interface ICoffeeMachine
{
    string Brew();
}
