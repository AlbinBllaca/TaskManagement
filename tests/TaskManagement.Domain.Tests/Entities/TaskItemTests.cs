using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Tests.Entities;

public class TaskItemTests
{
    // Kohë fikse: testi jep të njëjtin rezultat sa herë që ekzekutohet
    private static readonly DateTime Now = new(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Later = Now.AddHours(1);

    private static TaskItem NewTask(DateOnly? dueDate = null) =>
        TaskItem.Create("Mëso teste", "përshkrim", TaskPriority.Medium, dueDate, Now);

    [Fact]
    public void Create_me_te_dhena_te_sakta_krijon_task_Todo()
    {
        var task = NewTask();

        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.Equal("Mëso teste", task.Title);
        Assert.Equal(TaskItemStatus.Todo, task.Status);
        Assert.Equal(Now, task.CreatedAtUtc);
        Assert.Null(task.UpdatedAtUtc);
        Assert.Null(task.CompletedAtUtc);
    }

    [Fact]
    public void Create_heq_hapesirat_rreth_titullit()
    {
        var task = TaskItem.Create("  Mëso teste  ", "   ", TaskPriority.Low, null, Now);

        Assert.Equal("Mëso teste", task.Title);
        Assert.Null(task.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_me_titull_bosh_hedh_DomainException(string title)
    {
        Assert.Throws<DomainException>(() =>
            TaskItem.Create(title, null, TaskPriority.Low, null, Now));
    }

    [Fact]
    public void Create_pranon_titullin_ne_kufi_por_jo_nje_karakter_me_shume()
    {
        var atLimit = new string('a', TaskItem.TitleMaxLength);

        var task = TaskItem.Create(atLimit, null, TaskPriority.Low, null, Now);

        Assert.Equal(atLimit, task.Title);
        Assert.Throws<DomainException>(() =>
            TaskItem.Create(atLimit + "a", null, TaskPriority.Low, null, Now));
    }

    [Fact]
    public void UpdateDetails_ndryshon_te_dhenat_dhe_UpdatedAtUtc()
    {
        var task = NewTask();

        task.UpdateDetails("Titull i ri", null, TaskPriority.High, new DateOnly(2026, 2, 1), Later);

        Assert.Equal("Titull i ri", task.Title);
        Assert.Null(task.Description);
        Assert.Equal(TaskPriority.High, task.Priority);
        Assert.Equal(new DateOnly(2026, 2, 1), task.DueDate);
        Assert.Equal(Later, task.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateDetails_kur_tasku_eshte_Done_hedh_DomainException()
    {
        // Arrange: përgatit
        var task = NewTask();
        task.MarkAsCompleted(Now);

        // Act: vepro
        var update = () => task.UpdateDetails("Titull i ri", null, TaskPriority.High, null, Later);

        // Assert: kontrollo
        Assert.Throws<DomainException>(update);
        Assert.Equal("Mëso teste", task.Title);
    }

    [Fact]
    public void ChangeStatus_ne_Done_ploteson_CompletedAtUtc()
    {
        var task = NewTask();

        task.ChangeStatus(TaskItemStatus.Done, Later);

        Assert.Equal(TaskItemStatus.Done, task.Status);
        Assert.Equal(Later, task.CompletedAtUtc);
    }

    [Fact]
    public void ChangeStatus_nga_Done_ne_InProgress_e_zbraz_CompletedAtUtc()
    {
        var task = NewTask();
        task.MarkAsCompleted(Now);

        task.ChangeStatus(TaskItemStatus.InProgress, Later);

        Assert.Equal(TaskItemStatus.InProgress, task.Status);
        Assert.Null(task.CompletedAtUtc);
    }

    [Fact]
    public void ChangeStatus_me_te_njejtin_status_nuk_ndryshon_asgje()
    {
        var task = NewTask();

        task.ChangeStatus(TaskItemStatus.Todo, Later);

        Assert.Null(task.UpdatedAtUtc);
    }

    [Theory]
    [InlineData(14, true)]  // afati ishte dje
    [InlineData(15, false)] // afati është sot
    [InlineData(16, false)] // afati është nesër
    public void IsOverdue_varet_nga_afati(int dueDay, bool expected)
    {
        var task = NewTask(new DateOnly(2026, 1, dueDay));

        Assert.Equal(expected, task.IsOverdue(new DateOnly(2026, 1, 15)));
    }

    [Fact]
    public void IsOverdue_eshte_false_kur_tasku_eshte_Done()
    {
        var task = NewTask(new DateOnly(2026, 1, 14));
        task.MarkAsCompleted(Now);

        Assert.False(task.IsOverdue(new DateOnly(2026, 1, 15)));
    }
}
