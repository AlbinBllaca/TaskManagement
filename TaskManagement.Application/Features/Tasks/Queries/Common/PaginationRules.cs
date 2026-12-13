using FluentValidation;

namespace TaskManagement.Application.Features.Tasks.Queries.Common;

internal static class PaginationRules
{
    public const int MaxPage = 1_000_000;
    public const int MaxPageSize = 100;

    public static void ApplyPagination<T>(
        this AbstractValidator<T> validator,
        Func<T, int> page,
        Func<T, int> pageSize)
    {
        validator.RuleFor(x => page(x))
            .InclusiveBetween(1, MaxPage)
            .WithName("Page")
            .WithMessage($"Faqja duhet të jetë nga 1 deri në {MaxPage}.");

        validator.RuleFor(x => pageSize(x))
            .InclusiveBetween(1, MaxPageSize)
            .WithName("PageSize")
            .WithMessage($"Madhësia e faqes duhet të jetë nga 1 deri në {MaxPageSize}.");
    }
}
