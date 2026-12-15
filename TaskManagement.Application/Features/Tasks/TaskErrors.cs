using TaskManagement.Application.Common.Results;

namespace TaskManagement.Application.Features.Tasks;

public static class TaskErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("Task.NotFound", $"Task-u me id '{id}' nuk u gjet.");

    public static readonly Error CompletedCannotBeEdited =
        Error.Conflict("Task.Completed", "Një task i përfunduar nuk mund të ndryshohet. Ndrysho statusin më parë.");
}
