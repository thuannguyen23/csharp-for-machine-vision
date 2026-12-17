namespace Lesson02.OOP;

public record InspectionResult(
    string ProductId,
    PixelPoint Position,
    double Width,
    bool IsPassed
);