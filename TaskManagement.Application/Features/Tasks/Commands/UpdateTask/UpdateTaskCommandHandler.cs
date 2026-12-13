using MediatR;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Results;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTask;

internal sealed class UpdateTaskCommandHandler(IAppDbContext db, TimeProvider timeProvider)
    : IRequestHandler<UpdateTaskCommand, Result>
{
    public async Task<Result> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        // Pa AsNoTracking: EF duhet ta gjurmojë entitetin që SaveChanges të dijë çfarë ndryshoi
        var task = await db.Tasks.FindAsync([request.Id], cancellationToken);

        if (task is null)
        {
            return TaskErrors.NotFound(request.Id);
        }

        if (task.Status == TaskItemStatus.Done)
        {
            return TaskErrors.CompletedCannotBeEdited;
        }

        task.UpdateDetails(
            request.Title,
            request.Description,
            request.Priority,
            request.DueDate,
            timeProvider.GetUtcNow().UtcDateTime);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
