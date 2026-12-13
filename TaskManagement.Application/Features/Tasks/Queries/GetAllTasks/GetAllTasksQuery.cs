using MediatR;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.Features.Tasks.Queries.Common;

namespace TaskManagement.Application.Features.Tasks.Queries.GetAllTasks;

public sealed record GetAllTasksQuery(int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<TaskSummaryDto>>;
