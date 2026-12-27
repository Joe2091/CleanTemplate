using CleanTemplate.Api.Extensions;
using CleanTemplate.Application.Common;
using CleanTemplate.Application.DTOs;
using CleanTemplate.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanTemplate.Api.Controllers;

[ApiController]
[Route("api/todo-items")]
public sealed class TodoItemsController(ITodoItemService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<TodoItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TodoItemDto>>> GetPage(
        [FromQuery] PageRequest request,
        CancellationToken cancellationToken) =>
        await service.GetPageAsync(request, cancellationToken);

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TodoItemDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoItemDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);

        return result.IsSuccess ? result.Value : this.ToProblem(result.Error);
    }

    [HttpPost]
    [ProducesResponseType<TodoItemDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoItemDto>> Create(
        CreateTodoItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = await service.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType<TodoItemDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoItemDto>> Update(
        Guid id,
        UpdateTodoItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(id, request, cancellationToken);

        return result.IsSuccess ? result.Value : this.ToProblem(result.Error);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(id, cancellationToken);

        return result.IsSuccess ? NoContent() : this.ToProblem(result.Error);
    }
}
