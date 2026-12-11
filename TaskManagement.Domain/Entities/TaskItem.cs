using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities;

public sealed class TaskItem
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    // Konstruktor bosh vetëm për EF Core (materializim nga databaza)
    private TaskItem()
    {
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    public static TaskItem Create(
        string title,
        string? description,
        TaskPriority priority,
        DateOnly? dueDate,
        DateTime utcNow)
    {
        var task = new TaskItem
        {
            Id = Guid.CreateVersion7(),
            Status = TaskItemStatus.Todo,
            CreatedAtUtc = utcNow
        };

        task.SetDetails(title, description, priority, dueDate);

        return task;
    }

    public void UpdateDetails(
        string title,
        string? description,
        TaskPriority priority,
        DateOnly? dueDate,
        DateTime utcNow)
    {
        if (Status == TaskItemStatus.Done)
        {
            throw new DomainException("Një task i përfunduar nuk mund të ndryshohet. Rihape më parë.");
        }

        SetDetails(title, description, priority, dueDate);
        UpdatedAtUtc = utcNow;
    }

    public void ChangeStatus(TaskItemStatus newStatus, DateTime utcNow)
    {
        if (!Enum.IsDefined(newStatus))
        {
            throw new DomainException($"Statusi '{newStatus}' nuk është i vlefshëm.");
        }

        if (Status == newStatus)
        {
            return;
        }

        Status = newStatus;
        CompletedAtUtc = newStatus == TaskItemStatus.Done ? utcNow : null;
        UpdatedAtUtc = utcNow;
    }

    public void MarkAsCompleted(DateTime utcNow) => ChangeStatus(TaskItemStatus.Done, utcNow);

    public bool IsOverdue(DateOnly today) =>
        Status != TaskItemStatus.Done && DueDate is not null && DueDate < today;

    private void SetDetails(string title, string? description, TaskPriority priority, DateOnly? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Titulli është i detyrueshëm.");
        }

        var trimmedTitle = title.Trim();
        if (trimmedTitle.Length > TitleMaxLength)
        {
            throw new DomainException($"Titulli nuk mund të kalojë {TitleMaxLength} karaktere.");
        }

        var trimmedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (trimmedDescription?.Length > DescriptionMaxLength)
        {
            throw new DomainException($"Përshkrimi nuk mund të kalojë {DescriptionMaxLength} karaktere.");
        }

        if (!Enum.IsDefined(priority))
        {
            throw new DomainException($"Prioriteti '{priority}' nuk është i vlefshëm.");
        }

        Title = trimmedTitle;
        Description = trimmedDescription;
        Priority = priority;
        DueDate = dueDate;
    }
}
