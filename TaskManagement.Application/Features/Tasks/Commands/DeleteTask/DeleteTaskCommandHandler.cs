using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Application.Common.Results;

namespace TaskManagement.Application.Features.Tasks.Commands.DeleteTask;

internal sealed class DeleteTaskCommandHandler(IAppDbContext db)
    : IRequestHandler<DeleteTaskCommand, Result>
{
    public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        // Një DELETE i vetëm në SQL, pa e ngarkuar entitetin më parë
        var deletedRows = await db.Tasks
            .Where(task => task.Id == request.Id)
            .ExecuteDeleteAsync(cancellationToken);

        return deletedRows == 0
            ? TaskErrors.NotFound(request.Id)
            : Result.Success();
    }
}
