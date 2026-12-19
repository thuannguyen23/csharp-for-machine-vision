namespace Lesson02.OOP;

public sealed record OperationResult<T>(
    bool Success,
    T Data,
    string? Error
);