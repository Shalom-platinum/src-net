namespace Company.ProjectName.Models;

/// <summary>
/// Represents a user in the system.
/// This is an example entity demonstrating inheritance from _BaseEntity.
/// </summary>
public class User : _BaseEntity
{
    /// <summary>
    /// Unique email address for the user.
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// User's full name.
    /// </summary>
    public string FullName { get; set; } = null!;

    /// <summary>
    /// Whether this user account is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Collection of roles assigned to this user.
    /// </summary>
    public ICollection<Role> Roles { get; set; } = new List<Role>();
}
