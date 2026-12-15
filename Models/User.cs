using System.ComponentModel.DataAnnotations;

namespace SimpleShop.Models;

/// <summary>
/// Registered user (either "Admin" or "Customer").
/// </summary>
public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    // Role is either "Admin" or "Customer"
    [Required]
    [StringLength(20)]
    public string Role { get; set; } = "Customer";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
