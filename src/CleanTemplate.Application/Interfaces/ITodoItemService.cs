using CleanTemplate.Application.Common;
using CleanTemplate.Application.DTOs;

namespace CleanTemplate.Application.Interfaces;

public interface ITodoItemService
{
    Task<PagedResult<TodoItemDto>> GetPageAsync(PageRequest request, CancellationToken cancellationToken = default);

    Task<Result<TodoItemDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TodoItemDto> CreateAsync(CreateTodoItemRequest request, CancellationToken cancellationToken = default);

    Task<Result<TodoItemDto>> UpdateAsync(Guid id, UpdateTodoItemRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
