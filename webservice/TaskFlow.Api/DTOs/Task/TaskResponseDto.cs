namespace TaskFlow.Api.DTOs.Task;

public record TaskResponseDto (
    Guid Id,
    string Title,
    string? Description,
    bool IsCompleted,
    DateTime CreatedAt
);