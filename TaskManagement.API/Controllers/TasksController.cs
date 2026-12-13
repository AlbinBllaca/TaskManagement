using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Features.Tasks.Queries.Common;
using TaskManagement.Application.Features.Tasks.Queries.GetAllTasks;
using TaskManagement.Application.Features.Tasks.Queries.GetTaskById;
using TaskManagement.Application.Features.Tasks.Queries.GetTasksByStatus;
using TaskManagement.Domain.Enums;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<TaskSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllTasksQuery(page, pageSize);

        if (await ValidateAsync(query, cancellationToken) is { } problem)
        {
            return ValidationProblem(problem);
        }

        return Ok(await sender.Send(query, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var task = await sender.Send(new GetTaskByIdQuery(id), cancellationToken);

        return task is null ? NotFound() : Ok(task);
    }

    [HttpGet("status/{status}")]
    [ProducesResponseType<PagedResult<TaskSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByStatus(
        TaskItemStatus status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTasksByStatusQuery(status, page, pageSize);

        if (await ValidateAsync(query, cancellationToken) is { } problem)
        {
            return ValidationProblem(problem);
        }

        return Ok(await sender.Send(query, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType<CreateTaskResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateTaskCommand command, CancellationToken cancellationToken)
    {
        if (await ValidateAsync(command, cancellationToken) is { } problem)
        {
            return ValidationProblem(problem);
        }

        var id = await sender.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, new CreateTaskResponse(id));
    }

    // PËRKOHËSISHT: e gjithë kjo metodë zhduket në Fazën 7 (ValidationBehavior)
    private async Task<ValidationProblemDetails?> ValidateAsync<T>(T request, CancellationToken cancellationToken)
    {
        var validator = HttpContext.RequestServices.GetRequiredService<IValidator<T>>();
        var result = await validator.ValidateAsync(request, cancellationToken);

        return result.IsValid ? null : new ValidationProblemDetails(result.ToDictionary());
    }
}
