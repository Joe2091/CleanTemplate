using CleanTemplate.Domain.Common;
using CleanTemplate.Domain.Enums;

namespace CleanTemplate.Domain.Entities;

public sealed class TodoItem : BaseEntity
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    public TodoItem(string title, string? description, TodoPriority priority)
    {
        SetDetails(title, description, priority);
    }

    // Used by EF Core.
    private TodoItem()
    {
    }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public TodoPriority Priority { get; private set; }

    public bool IsCompleted { get; private set; }

    public void Update(string title, string? description, TodoPriority priority, bool isCompleted)
    {
        SetDetails(title, description, priority);
        IsCompleted = isCompleted;
    }

    private void SetDetails(string title, string? description, TodoPriority priority)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(title.Length, TitleMaxLength, nameof(title));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(description?.Length ?? 0, DescriptionMaxLength, nameof(description));

        Title = title;
        Description = description;
        Priority = priority;
    }
}
