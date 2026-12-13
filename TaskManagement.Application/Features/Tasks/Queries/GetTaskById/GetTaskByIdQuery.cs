using MediatR;
using TaskManagement.Application.Common.Results;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTaskById;

public sealed record GetTaskByIdQuery(Guid Id) : IRequest<Result<TaskDetailsDto>>;
