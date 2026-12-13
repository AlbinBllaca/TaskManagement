using MediatR;
using TaskManagement.Application.Common.Results;

namespace TaskManagement.Application.Features.Tasks.Commands.DeleteTask;

public sealed record DeleteTaskCommand(Guid Id) : IRequest<Result>;
