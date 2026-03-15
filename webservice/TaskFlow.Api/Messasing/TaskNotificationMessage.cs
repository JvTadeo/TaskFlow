namespace TaskFlow.Api.Messaging;

public record TaskNotificationMessage(
    Guid TaskId,
    string TaskTitle,
    Guid UserId
);