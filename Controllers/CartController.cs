using Microsoft.AspNetCore.Mvc;
using SimpleShop.Data;
using SimpleShop.Helpers;
using SimpleShop.Models;

namespace SimpleShop.Controllers;

/// <summary>
/// Manages the user's Session-based shopping cart.
/// </summary>
public class CartController : Controller
{
    private const string CartKey = "ShoppingCart";
    private readonly AppDbContext _db;

    public CartController(AppDbContext db)
    {
        _db = db;
    }

    private List<CartItem> GetCart() =>
        HttpContext.Session.GetJson<List<CartItem>>(CartKey) ?? new List<CartItem>();

    private void SaveCart(List<CartItem> cart) =>
        HttpContext.Session.SetJson(CartKey, cart);

    // GET: /Cart
    public IActionResult Index()
    {
        return View(GetCart());
    }

    // POST: /Cart/Add
    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product == null || product.Stock <= 0)
        {
            TempData["Error"] = "Sorry, this product is currently out of stock.";
            return RedirectToAction("Index", "Home");
        }

        quantity = Math.Max(1, quantity);
        var cart = GetCart();
        var existing = cart.FirstOrDefault(x => x.ProductId == productId);

        if (existing != null)
        {
            existing.Quantity = Math.Min(existing.Quantity + quantity, product.Stock);
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Quantity = Math.Min(quantity, product.Stock)
            });
        }

        SaveCart(cart);
        TempData["Success"] = $"{product.Name} added to your cart.";

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Update
    [HttpPost]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);

        if (item != null)
        {
            if (quantity <= 0)
            {
                cart.Remove(item);
            }
            else
            {
                var product = await _db.Products.FindAsync(productId);
                var maxStock = product?.Stock ?? quantity;
                item.Quantity = Math.Min(quantity, maxStock);
            }
            SaveCart(cart);
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Remove
    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(x => x.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    // POST: /Cart/Clear
    [HttpPost]
    public IActionResult Clear()
    {
        HttpContext.Session.Remove(CartKey);
        return RedirectToAction(nameof(Index));
    }
}
