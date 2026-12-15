using System.ComponentModel.DataAnnotations;

namespace SimpleShop.Models;

/// <summary>
/// Product category (e.g., Electronics, Fashion, Home & Living).
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required")]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    // Navigation property: one category has many products
    public List<Product> Products { get; set; } = new();
}
