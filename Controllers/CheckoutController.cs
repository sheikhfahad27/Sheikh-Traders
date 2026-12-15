using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SimpleShop.Data;
using SimpleShop.Helpers;
using SimpleShop.Models;

namespace SimpleShop.Controllers;

/// <summary>
/// Handles checkout form, stock validation, and order creation.
/// </summary>
public class CheckoutController : Controller
{
    private const string CartKey = "ShoppingCart";
    private readonly AppDbContext _db;

    public CheckoutController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /Checkout
    public IActionResult Index()
    {
        var cart = HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new List<CartItem>();
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty. Add items before checking out.";
            return RedirectToAction("Index", "Home");
        }

        var vm = new CheckoutViewModel
        {
            CartItems = cart,
            CustomerName = User.Identity?.IsAuthenticated == true ? (User.Identity.Name ?? "") : "",
            CustomerEmail = User.FindFirstValue(ClaimTypes.Email) ?? ""
        };

        return View(vm);
    }

    // POST: /Checkout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel vm)
    {
        var cart = HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new List<CartItem>();
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Home");
        }

        vm.CartItems = cart;
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        // Verify stock and build order items using real DB prices
        var orderItems = new List<OrderItem>();
        decimal totalAmount = 0;

        foreach (var item in cart)
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            if (product == null || product.Stock < item.Quantity)
            {
                ModelState.AddModelError("", $"Insufficient stock for {item.ProductName}.");
                return View(vm);
            }

            product.Stock -= item.Quantity;
            totalAmount += product.Price * item.Quantity;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = item.Quantity
            });
        }

        int? userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        var order = new Order
        {
            OrderNumber = $"ORD-{Random.Shared.Next(10000, 99999)}",
            UserId = userId,
            CustomerName = vm.CustomerName.Trim(),
            CustomerEmail = vm.CustomerEmail.Trim(),
            Phone = vm.Phone.Trim(),
            ShippingAddress = vm.ShippingAddress.Trim(),
            City = vm.City.Trim(),
            TotalAmount = totalAmount,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow,
            Items = orderItems
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Empty the shopping cart
        HttpContext.Session.Remove(CartKey);

        return RedirectToAction(nameof(Success), new { orderNumber = order.OrderNumber });
    }

    // GET: /Checkout/Success?orderNumber=ORD-12345
    public IActionResult Success(string orderNumber)
    {
        ViewBag.OrderNumber = orderNumber;
        return View();
    }
}
