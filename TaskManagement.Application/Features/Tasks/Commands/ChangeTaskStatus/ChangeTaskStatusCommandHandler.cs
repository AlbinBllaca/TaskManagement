using MediatR;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Results;

namespace TaskManagement.Application.Features.Tasks.Commands.ChangeTaskStatus;

internal sealed class ChangeTaskStatusCommandHandler(IAppDbContext db, TimeProvider timeProvider)
    : IRequestHandler<ChangeTaskStatusCommand, Result>
{
    public async Task<Result> Handle(ChangeTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.FindAsync([request.Id], cancellationToken);

        if (task is null)
        {
            return TaskErrors.NotFound(request.Id);
        }

        task.ChangeStatus(request.Status, timeProvider.GetUtcNow().UtcDateTime);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
