using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleShop.Models;

/// <summary>
/// Customer order header containing shipping details and total amount.
/// </summary>
public class Order
{
    public int Id { get; set; }

    [StringLength(30)]
    public string OrderNumber { get; set; } = string.Empty;

    // Nullable so guest checkout also works smoothly
    public int? UserId { get; set; }
    public User? User { get; set; }

    [Required, StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string City { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    // Pending, Processing, Shipped, Delivered, Cancelled
    [Required, StringLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = new();
}
