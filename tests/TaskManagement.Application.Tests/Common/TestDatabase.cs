using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Application.Tests.Common;

/// <summary>
/// Databazë SQLite në memorie: çdo test merr një të re dhe bosh. PostgreSQL nuk preket fare.
/// </summary>
internal sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public TestDatabase()
    {
        // Databaza në memorie jeton vetëm sa kohë lidhja është e hapur
        _connection.Open();

        using var db = CreateContext();
        db.Database.EnsureCreated();
    }

    // Context i ri çdo herë, që testi të lexojë nga databaza dhe jo nga memoria e EF
    public AppDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);

    public async Task<TaskItem> AddTaskAsync(
        DateTime utcNow,
        string title = "Task ekzistues",
        TaskItemStatus status = TaskItemStatus.Todo)
    {
        var task = TaskItem.Create(title, null, TaskPriority.Low, null, utcNow);
        task.ChangeStatus(status, utcNow);

        await using var db = CreateContext();
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        return task;
    }

    public async Task<TaskItem?> FindTaskAsync(Guid id)
    {
        await using var db = CreateContext();
        return await db.Tasks.AsNoTracking().FirstOrDefaultAsync(task => task.Id == id);
    }

    public void Dispose() => _connection.Dispose();
}
