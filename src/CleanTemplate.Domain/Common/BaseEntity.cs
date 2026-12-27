namespace CleanTemplate.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <summary>Set when the entity is first saved.</summary>
    public DateTime CreatedAtUtc { get; private set; }

    /// <summary>Set every time the entity is saved.</summary>
    public DateTime UpdatedAtUtc { get; private set; }
}
