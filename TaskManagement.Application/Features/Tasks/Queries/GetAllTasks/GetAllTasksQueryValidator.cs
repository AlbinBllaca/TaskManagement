using FluentValidation;
using TaskManagement.Application.Features.Tasks.Queries.Common;

namespace TaskManagement.Application.Features.Tasks.Queries.GetAllTasks;

internal sealed class GetAllTasksQueryValidator : AbstractValidator<GetAllTasksQuery>
{
    public GetAllTasksQueryValidator()
    {
        this.ApplyPagination(x => x.Page, x => x.PageSize);
    }
}
