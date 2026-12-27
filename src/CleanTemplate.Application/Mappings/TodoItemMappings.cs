using CleanTemplate.Application.DTOs;
using CleanTemplate.Domain.Entities;

namespace CleanTemplate.Application.Mappings;

internal static class TodoItemMappings
{
    public static TodoItemDto ToDto(this TodoItem item) => new(
        item.Id,
        item.Title,
        item.Description,
        item.Priority,
        item.IsCompleted,
        item.CreatedAtUtc,
        item.UpdatedAtUtc);
}
