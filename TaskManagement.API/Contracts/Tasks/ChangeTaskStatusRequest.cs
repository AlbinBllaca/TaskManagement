using System.Text.Json.Serialization;
using TaskManagement.Domain.Enums;

namespace TaskManagement.API.Contracts.Tasks;

public sealed record ChangeTaskStatusRequest([property: JsonRequired] TaskItemStatus Status);
