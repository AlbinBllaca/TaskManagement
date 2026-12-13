using FluentValidation;
using TaskManagement.Application.Features.Tasks.Queries.Common;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasksByStatus;

internal sealed class GetTasksByStatusQueryValidator : AbstractValidator<GetTasksByStatusQuery>
{
    public GetTasksByStatusQueryValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Statusi nuk është i vlefshëm.");

        this.ApplyPagination(x => x.Page, x => x.PageSize);
    }
}
