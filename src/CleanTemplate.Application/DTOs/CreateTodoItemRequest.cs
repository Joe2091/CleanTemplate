using System.ComponentModel.DataAnnotations;
using CleanTemplate.Domain.Entities;
using CleanTemplate.Domain.Enums;

namespace CleanTemplate.Application.DTOs;

public sealed record CreateTodoItemRequest(
    [Required, StringLength(TodoItem.TitleMaxLength)] string Title,
    [StringLength(TodoItem.DescriptionMaxLength)] string? Description = null,
    TodoPriority Priority = TodoPriority.Medium);
