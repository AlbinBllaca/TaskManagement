using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Results;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTaskById;

internal sealed class GetTaskByIdQueryHandler(IAppDbContext db)
    : IRequestHandler<GetTaskByIdQuery, Result<TaskDetailsDto>>
{
    public async Task<Result<TaskDetailsDto>> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks
            .AsNoTracking()
            .Where(task => task.Id == request.Id)
            .Select(task => new TaskDetailsDto(
                task.Id,
                task.Title,
                task.Description,
                task.Status,
                task.Priority,
                task.DueDate,
                task.CreatedAtUtc,
                task.UpdatedAtUtc,
                task.CompletedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        if (task is null)
        {
            return TaskErrors.NotFound(request.Id);
        }

        return task;
    }
}
