using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common.Extensions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.Features.Tasks.Queries.Common;

namespace TaskManagement.Application.Features.Tasks.Queries.GetAllTasks;

internal sealed class GetAllTasksQueryHandler(IAppDbContext db)
    : IRequestHandler<GetAllTasksQuery, PagedResult<TaskSummaryDto>>
{
    public Task<PagedResult<TaskSummaryDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        return db.Tasks
            .AsNoTracking()
            .OrderByDescending(task => task.CreatedAtUtc)
            .ThenBy(task => task.Id)
            .Select(TaskSummaryDto.Projection)
            .ToPagedResultAsync(request.Page, request.PageSize, cancellationToken);
    }
}
