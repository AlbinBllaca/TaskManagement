using MediatR;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.Features.Tasks.Queries.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasksByStatus;

public sealed record GetTasksByStatusQuery(TaskItemStatus Status, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<TaskSummaryDto>>;
