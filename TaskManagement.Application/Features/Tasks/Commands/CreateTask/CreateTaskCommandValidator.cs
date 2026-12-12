using FluentValidation;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Commands.CreateTask;

internal sealed class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Titulli është i detyrueshëm.")
            .MaximumLength(TaskItem.TitleMaxLength)
            .WithMessage($"Titulli nuk mund të kalojë {TaskItem.TitleMaxLength} karaktere.");

        RuleFor(x => x.Description)
            .MaximumLength(TaskItem.DescriptionMaxLength)
            .WithMessage($"Përshkrimi nuk mund të kalojë {TaskItem.DescriptionMaxLength} karaktere.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Prioriteti nuk është i vlefshëm.");

        RuleFor(x => x.DueDate)
            .Must(dueDate => dueDate is null
                || dueDate >= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .WithMessage("Afati nuk mund të jetë në të kaluarën.");
    }
}
