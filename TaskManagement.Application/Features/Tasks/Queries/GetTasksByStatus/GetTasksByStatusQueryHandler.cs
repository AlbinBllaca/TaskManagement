using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common.Extensions;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.Features.Tasks.Queries.Common;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasksByStatus;

internal sealed class GetTasksByStatusQueryHandler(IAppDbContext db)
    : IRequestHandler<GetTasksByStatusQuery, PagedResult<TaskSummaryDto>>
{
    public Task<PagedResult<TaskSummaryDto>> Handle(GetTasksByStatusQuery request, CancellationToken cancellationToken)
    {
        return db.Tasks
            .AsNoTracking()
            .Where(task => task.Status == request.Status)
            .OrderByDescending(task => task.CreatedAtUtc)
            .ThenBy(task => task.Id)
            .Select(TaskSummaryDto.Projection)
            .ToPagedResultAsync(request.Page, request.PageSize, cancellationToken);
    }
}
