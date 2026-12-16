using TaskManagement.Application.Common.Results;
using TaskManagement.Application.Features.Tasks.Queries.GetAllTasks;
using TaskManagement.Application.Features.Tasks.Queries.GetTaskById;
using TaskManagement.Application.Features.Tasks.Queries.GetTasksByStatus;
using TaskManagement.Application.Tests.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Tests.Features.Tasks;

public sealed class QueryHandlerTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);

    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task GetTaskById_ekzistues_kthen_detajet()
    {
        var task = await _database.AddTaskAsync(Now, "Mëso teste");
        await using var db = _database.CreateContext();

        var result = await new GetTaskByIdQueryHandler(db).Handle(
            new GetTaskByIdQuery(task.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(task.Id, result.Value.Id);
        Assert.Equal("Mëso teste", result.Value.Title);
    }

    [Fact]
    public async Task GetTaskById_qe_nuk_ekziston_kthen_NotFound()
    {
        await using var db = _database.CreateContext();

        var result = await new GetTaskByIdQueryHandler(db).Handle(
            new GetTaskByIdQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error?.Type);
    }

    [Fact]
    public async Task GetAllTasks_kthen_faqen_e_duhur_me_me_te_rejat_te_parat()
    {
        await _database.AddTaskAsync(Now, "i pari");
        await _database.AddTaskAsync(Now.AddMinutes(1), "i dyti");
        await _database.AddTaskAsync(Now.AddMinutes(2), "i treti");
        await using var db = _database.CreateContext();
        var handler = new GetAllTasksQueryHandler(db);

        var page1 = await handler.Handle(new GetAllTasksQuery(Page: 1, PageSize: 2), CancellationToken.None);
        var page2 = await handler.Handle(new GetAllTasksQuery(Page: 2, PageSize: 2), CancellationToken.None);

        Assert.Equal(["i treti", "i dyti"], page1.Items.Select(task => task.Title));
        Assert.Equal(["i pari"], page2.Items.Select(task => task.Title));
        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(2, page1.TotalPages);
        Assert.True(page1.HasNextPage);
        Assert.False(page2.HasNextPage);
    }

    [Fact]
    public async Task GetTasksByStatus_kthen_vetem_ate_status()
    {
        await _database.AddTaskAsync(Now, "hapur");
        await _database.AddTaskAsync(Now, "mbyllur", TaskItemStatus.Done);
        await using var db = _database.CreateContext();

        var result = await new GetTasksByStatusQueryHandler(db).Handle(
            new GetTasksByStatusQuery(TaskItemStatus.Done), CancellationToken.None);

        Assert.Equal("mbyllur", Assert.Single(result.Items).Title);
    }
}
