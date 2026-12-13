using System.Linq.Expressions;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Queries.Common;

public sealed record TaskSummaryDto(
    Guid Id,
    string Title,
    TaskItemStatus Status,
    TaskPriority Priority,
    DateOnly? DueDate)
{
    // Projeksion që EF Core e përkthen në SQL: lexon vetëm këto 5 kolona
    public static readonly Expression<Func<TaskItem, TaskSummaryDto>> Projection =
        task => new TaskSummaryDto(
            task.Id,
            task.Title,
            task.Status,
            task.Priority,
            task.DueDate);
}
