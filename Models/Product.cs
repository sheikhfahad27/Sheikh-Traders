using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleShop.Models;

/// <summary>
/// Store product entity displayed in the storefront and managed in Admin.
/// </summary>
public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 999999.99, ErrorMessage = "Price must be greater than 0")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Stock cannot be negative")]
    public int Stock { get; set; }

    [StringLength(300)]
    public string ImageUrl { get; set; } = "/images/products/default.svg";

    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key to Category
    [Required(ErrorMessage = "Please select a category")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
