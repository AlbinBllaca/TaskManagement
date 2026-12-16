using FluentValidation;
using Microsoft.Extensions.Time.Testing;
using TaskManagement.Application.Behaviors;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Tests.Behaviors;

public class ValidationBehaviorTests
{
    private static readonly Guid HandlerResult = Guid.NewGuid();

    private bool _handlerWasCalled;

    // Zëvendëson handler-in e vërtetë: vetëm shënon që u thirr
    private Task<Guid> FakeHandler(CancellationToken cancellationToken)
    {
        _handlerWasCalled = true;
        return Task.FromResult(HandlerResult);
    }

    private static CreateTaskCommand Command(string title) => new(title, null, TaskPriority.Low, null);

    [Fact]
    public async Task Kur_ka_gabime_hedh_ValidationException_dhe_handleri_nuk_thirret()
    {
        var behavior = new ValidationBehavior<CreateTaskCommand, Guid>(
            [new CreateTaskCommandValidator(new FakeTimeProvider())]);

        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(Command(title: ""), FakeHandler, CancellationToken.None));

        Assert.Contains(exception.Errors, error => error.PropertyName == "Title");
        Assert.False(_handlerWasCalled);
    }

    [Fact]
    public async Task Kur_nuk_ka_gabime_handleri_thirret()
    {
        var behavior = new ValidationBehavior<CreateTaskCommand, Guid>(
            [new CreateTaskCommandValidator(new FakeTimeProvider())]);

        var result = await behavior.Handle(Command("Mëso teste"), FakeHandler, CancellationToken.None);

        Assert.True(_handlerWasCalled);
        Assert.Equal(HandlerResult, result);
    }

    [Fact]
    public async Task Kur_nuk_ka_validator_handleri_thirret()
    {
        var behavior = new ValidationBehavior<CreateTaskCommand, Guid>([]);

        await behavior.Handle(Command(title: ""), FakeHandler, CancellationToken.None);

        Assert.True(_handlerWasCalled);
    }
}
