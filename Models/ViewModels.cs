using System.ComponentModel.DataAnnotations;

namespace SimpleShop.Models;

/// <summary>
/// Simple ViewModels used by forms and the Admin Dashboard.
/// </summary>
public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full name is required"), StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Full name is required"), StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required"), StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Shipping address is required"), StringLength(250)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required"), StringLength(80)]
    public string City { get; set; } = string.Empty;

    public List<CartItem> CartItems { get; set; } = new();
    public decimal GrandTotal => CartItems.Sum(x => x.Total);
}

public class ProductFormViewModel
{
    public Product Product { get; set; } = new();
    public IFormFile? ImageFile { get; set; }
    public List<Category> Categories { get; set; } = new();
}

public class AdminDashboardViewModel
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalProducts { get; set; }
    public int PendingOrders { get; set; }
    public int TotalCustomers { get; set; }

    public List<Order> RecentOrders { get; set; } = new();
    public List<Product> LowStockProducts { get; set; } = new();

    // Chart data: last 6 months revenue & order counts
    public List<string> ChartLabels { get; set; } = new();
    public List<decimal> ChartRevenue { get; set; } = new();
    public List<int> ChartOrderCounts { get; set; } = new();
}
