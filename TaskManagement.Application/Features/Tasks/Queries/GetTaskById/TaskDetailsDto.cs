using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTaskById;

public sealed record TaskDetailsDto(
    Guid Id,
    string Title,
    string? Description,
    TaskItemStatus Status,
    TaskPriority Priority,
    DateOnly? DueDate,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    DateTime? CompletedAtUtc);
