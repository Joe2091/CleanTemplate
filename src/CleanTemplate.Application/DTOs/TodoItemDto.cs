using CleanTemplate.Domain.Enums;

namespace CleanTemplate.Application.DTOs;

public sealed record TodoItemDto(
    Guid Id,
    string Title,
    string? Description,
    TodoPriority Priority,
    bool IsCompleted,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
