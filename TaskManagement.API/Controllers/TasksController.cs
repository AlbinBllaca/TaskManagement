using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<CreateTaskResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        CreateTaskCommand command,
        [FromServices] IValidator<CreateTaskCommand> validator, // PËRKOHËSISHT: hiqet në Fazën 7 (ValidationBehavior)
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
            return ValidationProblem(new ValidationProblemDetails(validation.ToDictionary()));

        var id = await sender.Send(command, cancellationToken);

        // Në Fazën 5 do kthehet në CreatedAtAction(nameof(GetById), ...)
        return Created($"/api/tasks/{id}", new CreateTaskResponse(id));
    }
}
