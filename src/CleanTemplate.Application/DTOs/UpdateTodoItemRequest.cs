using System.ComponentModel.DataAnnotations;
using CleanTemplate.Domain.Entities;
using CleanTemplate.Domain.Enums;

namespace CleanTemplate.Application.DTOs;

// The value types are nullable so that a missing field is rejected instead of silently becoming the default.
public sealed record UpdateTodoItemRequest(
    [Required, StringLength(TodoItem.TitleMaxLength)] string Title,
    [StringLength(TodoItem.DescriptionMaxLength)] string? Description,
    [Required] TodoPriority? Priority,
    [Required] bool? IsCompleted);
