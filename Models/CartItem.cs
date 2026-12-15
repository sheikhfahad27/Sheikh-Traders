namespace SimpleShop.Models;

/// <summary>
/// Lightweight item stored in the user's Session shopping cart.
/// </summary>
public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int Quantity { get; set; }

    public decimal Total => Price * Quantity;
}
