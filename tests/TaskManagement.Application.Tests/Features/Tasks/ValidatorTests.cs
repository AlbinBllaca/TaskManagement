using FluentValidation.TestHelper;
using Microsoft.Extensions.Time.Testing;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Features.Tasks.Queries.GetAllTasks;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Tests.Features.Tasks;

public class ValidatorTests
{
    // "Sot" në këto teste është gjithmonë 15 janar 2026
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 1, 15, 10, 0, 0, TimeSpan.Zero));

    private static CreateTaskCommand ValidCommand() =>
        new("Mëso teste", null, TaskPriority.Medium, new DateOnly(2026, 1, 15));

    [Fact]
    public void CreateTask_me_te_dhena_te_sakta_nuk_ka_gabime()
    {
        var result = new CreateTaskCommandValidator(_clock).TestValidate(ValidCommand());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateTask_me_titull_bosh_ka_gabim_te_Title()
    {
        var result = new CreateTaskCommandValidator(_clock).TestValidate(ValidCommand() with { Title = "" });

        result.ShouldHaveValidationErrorFor(x => x.Title).WithErrorMessage("Titulli është i detyrueshëm.");
    }

    [Fact]
    public void CreateTask_me_titull_shume_te_gjate_ka_gabim_te_Title()
    {
        var command = ValidCommand() with { Title = new string('a', TaskItem.TitleMaxLength + 1) };

        var result = new CreateTaskCommandValidator(_clock).TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void CreateTask_me_afat_dje_ka_gabim_te_DueDate()
    {
        var command = ValidCommand() with { DueDate = new DateOnly(2026, 1, 14) };

        var result = new CreateTaskCommandValidator(_clock).TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DueDate);
    }

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1_000_000, 100, true)]
    [InlineData(0, 20, false)]
    [InlineData(1_000_001, 20, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 101, false)]
    public void GetAllTasks_kontrollon_kufijte_e_faqosjes(int page, int pageSize, bool isValid)
    {
        var result = new GetAllTasksQueryValidator().Validate(new GetAllTasksQuery(page, pageSize));

        Assert.Equal(isValid, result.IsValid);
    }
}
