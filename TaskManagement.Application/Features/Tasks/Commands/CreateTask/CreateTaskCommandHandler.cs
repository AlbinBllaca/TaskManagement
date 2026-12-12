using MediatR;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Commands.CreateTask;

internal sealed class CreateTaskCommandHandler(IAppDbContext db, TimeProvider timeProvider)
    : IRequestHandler<CreateTaskCommand, Guid>
{
    public async Task<Guid> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = TaskItem.Create(
            request.Title,
            request.Description,
            request.Priority,
            request.DueDate,
            timeProvider.GetUtcNow().UtcDateTime);

        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);

        return task.Id;
    }
}
