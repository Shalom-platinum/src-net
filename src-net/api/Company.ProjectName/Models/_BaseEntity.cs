namespace Company.ProjectName.Models;

/// <summary>
/// Abstract base class for domain entities with built-in audit trail support.
/// All entities in the Domain layer should inherit from this class to ensure
/// consistent tracking of creation and modification metadata.
/// </summary>
public abstract class _BaseEntity
{
    /// <summary>
    /// Unique identifier for the entity (primary key).
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Username or user ID of the person who created this entity.
    /// </summary>
    public string CreatedBy { get; set; } = null!;

    /// <summary>
    /// Timestamp when this entity was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Username or user ID of the person who last modified this entity.
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Timestamp when this entity was last modified (UTC).
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Optimistic concurrency token for preventing lost updates.
    /// Incremented each time the entity is modified.
    /// </summary>
    public int Version { get; set; } = 1;
}
