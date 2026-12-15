using MediatR;
using TaskManagement.Application.Common.Results;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Commands.ChangeTaskStatus;

public sealed record ChangeTaskStatusCommand(Guid Id, TaskItemStatus Status) : IRequest<Result>;
