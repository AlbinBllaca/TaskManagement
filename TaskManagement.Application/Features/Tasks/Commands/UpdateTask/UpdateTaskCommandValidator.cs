using FluentValidation;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTask;

internal sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id është i detyrueshëm.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Titulli është i detyrueshëm.")
            .MaximumLength(TaskItem.TitleMaxLength)
            .WithMessage($"Titulli nuk mund të kalojë {TaskItem.TitleMaxLength} karaktere.");

        RuleFor(x => x.Description)
            .MaximumLength(TaskItem.DescriptionMaxLength)
            .WithMessage($"Përshkrimi nuk mund të kalojë {TaskItem.DescriptionMaxLength} karaktere.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Prioriteti nuk është i vlefshëm.");
    }
}
