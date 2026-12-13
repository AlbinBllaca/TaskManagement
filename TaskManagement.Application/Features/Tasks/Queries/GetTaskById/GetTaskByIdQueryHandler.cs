using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common.Interfaces;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTaskById;

internal sealed class GetTaskByIdQueryHandler(IAppDbContext db)
    : IRequestHandler<GetTaskByIdQuery, TaskDetailsDto?>
{
    public async Task<TaskDetailsDto?> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        return await db.Tasks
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
    }
}
