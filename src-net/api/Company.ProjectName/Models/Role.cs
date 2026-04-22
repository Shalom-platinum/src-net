namespace Company.ProjectName.Models;

/// <summary>
/// Represents a role in the system.
/// Roles are used to define permissions and responsibilities.
/// </summary>
public class Role : _BaseEntity
{
    /// <summary>
    /// Unique name of the role (e.g., "Administrator", "Editor", "Viewer").
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Description of the role's purpose and responsibilities.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Collection of users assigned this role.
    /// </summary>
    public ICollection<User> Users { get; set; } = new List<User>();
}
