using FluentValidation;

namespace TaskManagement.Application.Features.Tasks.Commands.ChangeTaskStatus;

internal sealed class ChangeTaskStatusCommandValidator : AbstractValidator<ChangeTaskStatusCommand>
{
    public ChangeTaskStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id është i detyrueshëm.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Statusi nuk është i vlefshëm.");
    }
}
