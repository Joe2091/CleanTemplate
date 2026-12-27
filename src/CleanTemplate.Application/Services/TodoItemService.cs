using CleanTemplate.Application.Common;
using CleanTemplate.Application.DTOs;
using CleanTemplate.Application.Interfaces;
using CleanTemplate.Application.Mappings;
using CleanTemplate.Domain.Entities;

namespace CleanTemplate.Application.Services;

public sealed class TodoItemService(IRepository<TodoItem> repository, IUnitOfWork unitOfWork) : ITodoItemService
{
    public async Task<PagedResult<TodoItemDto>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default)
    {
        var page = await repository.GetPageAsync(request, cancellationToken);

        return page.Map(item => item.ToDto());
    }

    public async Task<Result<TodoItemDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);

        return item is null ? NotFound(id) : item.ToDto();
    }

    public async Task<TodoItemDto> CreateAsync(
        CreateTodoItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var item = new TodoItem(request.Title, request.Description, request.Priority);

        repository.Add(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return item.ToDto();
    }

    public async Task<Result<TodoItemDto>> UpdateAsync(
        Guid id,
        UpdateTodoItemRequest request,
        CancellationToken cancellationToken = default)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return NotFound(id);
        }

        item.Update(
            request.Title,
            request.Description,
            request.Priority ?? item.Priority,
            request.IsCompleted ?? item.IsCompleted);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return item.ToDto();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return NotFound(id);
        }

        repository.Remove(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static Error NotFound(Guid id) => Error.NotFound("TodoItem.NotFound", $"Todo item '{id}' was not found.");
}
