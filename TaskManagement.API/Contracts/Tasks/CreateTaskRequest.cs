using System.Text.Json.Serialization;
using TaskManagement.Domain.Enums;

namespace TaskManagement.API.Contracts.Tasks;

public sealed record CreateTaskRequest(
    [property: JsonRequired] string Title,
    string? Description,
    [property: JsonRequired] TaskPriority Priority,
    DateOnly? DueDate);
