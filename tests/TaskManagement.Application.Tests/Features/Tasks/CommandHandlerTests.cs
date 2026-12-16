using Microsoft.Extensions.Time.Testing;
using TaskManagement.Application.Common.Results;
using TaskManagement.Application.Features.Tasks;
using TaskManagement.Application.Features.Tasks.Commands.ChangeTaskStatus;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Features.Tasks.Commands.DeleteTask;
using TaskManagement.Application.Features.Tasks.Commands.UpdateTask;
using TaskManagement.Application.Tests.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Tests.Features.Tasks;

public sealed class CommandHandlerTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 1, 15, 10, 0, 0, TimeSpan.Zero));

    private DateTime Now => _clock.GetUtcNow().UtcDateTime;

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task CreateTask_e_ruan_taskun_ne_databaze()
    {
        await using var db = _database.CreateContext();
        var handler = new CreateTaskCommandHandler(db, _clock);

        var id = await handler.Handle(
            new CreateTaskCommand("Mëso teste", null, TaskPriority.High, null), CancellationToken.None);

        var saved = await _database.FindTaskAsync(id);
        Assert.NotNull(saved);
        Assert.Equal("Mëso teste", saved.Title);
        Assert.Equal(TaskPriority.High, saved.Priority);
        Assert.Equal(Now, saved.CreatedAtUtc);
    }

    [Fact]
    public async Task UpdateTask_ekzistues_i_ruan_ndryshimet()
    {
        var task = await _database.AddTaskAsync(Now);
        _clock.Advance(TimeSpan.FromHours(1));
        await using var db = _database.CreateContext();

        var result = await new UpdateTaskCommandHandler(db, _clock).Handle(
            new UpdateTaskCommand(task.Id, "Titull i ri", null, TaskPriority.High, null), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await _database.FindTaskAsync(task.Id);
        Assert.Equal("Titull i ri", saved!.Title);
        Assert.Equal(Now, saved.UpdatedAtUtc);
    }

    [Fact]
    public async Task UpdateTask_qe_nuk_ekziston_kthen_NotFound()
    {
        await using var db = _database.CreateContext();

        var result = await new UpdateTaskCommandHandler(db, _clock).Handle(
            new UpdateTaskCommand(Guid.NewGuid(), "Titull", null, TaskPriority.Low, null), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task UpdateTask_kur_eshte_Done_kthen_Conflict_dhe_nuk_ndryshon_asgje()
    {
        var task = await _database.AddTaskAsync(Now, "Titulli i vjetër", TaskItemStatus.Done);
        await using var db = _database.CreateContext();

        var result = await new UpdateTaskCommandHandler(db, _clock).Handle(
            new UpdateTaskCommand(task.Id, "Titull i ri", null, TaskPriority.High, null), CancellationToken.None);

        Assert.Equal(TaskErrors.CompletedCannotBeEdited, result.Error);
        Assert.Equal("Titulli i vjetër", (await _database.FindTaskAsync(task.Id))!.Title);
    }

    [Fact]
    public async Task ChangeTaskStatus_ne_Done_e_ruan_statusin()
    {
        var task = await _database.AddTaskAsync(Now);
        await using var db = _database.CreateContext();

        var result = await new ChangeTaskStatusCommandHandler(db, _clock).Handle(
            new ChangeTaskStatusCommand(task.Id, TaskItemStatus.Done), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await _database.FindTaskAsync(task.Id);
        Assert.Equal(TaskItemStatus.Done, saved!.Status);
        Assert.Equal(Now, saved.CompletedAtUtc);
    }

    [Fact]
    public async Task DeleteTask_e_fshin_vetem_ate_task()
    {
        var toDelete = await _database.AddTaskAsync(Now);
        var other = await _database.AddTaskAsync(Now);
        await using var db = _database.CreateContext();

        var result = await new DeleteTaskCommandHandler(db).Handle(
            new DeleteTaskCommand(toDelete.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(await _database.FindTaskAsync(toDelete.Id));
        Assert.NotNull(await _database.FindTaskAsync(other.Id));
    }

    [Fact]
    public async Task DeleteTask_qe_nuk_ekziston_kthen_NotFound()
    {
        await using var db = _database.CreateContext();

        var result = await new DeleteTaskCommandHandler(db).Handle(
            new DeleteTaskCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
    }
}
