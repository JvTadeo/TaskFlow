namespace TaskFlow.Api.DTOs.Task;

public record UpdateTaskDto(string Title, string? Description, bool IsCompleted);