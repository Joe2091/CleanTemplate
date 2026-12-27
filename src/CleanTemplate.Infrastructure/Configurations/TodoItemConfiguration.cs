using CleanTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanTemplate.Infrastructure.Configurations;

internal sealed class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(EntityTypeBuilder<TodoItem> builder)
    {
        builder.Property(item => item.Title).HasMaxLength(TodoItem.TitleMaxLength);
        builder.Property(item => item.Description).HasMaxLength(TodoItem.DescriptionMaxLength);

        // Stored as text, so that reordering the enum does not change existing rows.
        builder.Property(item => item.Priority).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(item => item.CreatedAtUtc);
    }
}
