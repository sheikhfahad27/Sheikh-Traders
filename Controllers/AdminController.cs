using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleShop.Data;
using SimpleShop.Models;

namespace SimpleShop.Controllers;

/// <summary>
/// Admin Dashboard controller for analytics, products, categories, and order management.
/// Protected so only users with Role = "Admin" can access it.
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    private static readonly string[] AllowedOrderStatuses =
        ["Pending", "Processing", "Shipped", "Delivered", "Cancelled"];

    public AdminController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // GET: /Admin
    public async Task<IActionResult> Index()
    {
        var orders = await _db.Orders.OrderByDescending(o => o.CreatedAt).ToListAsync();
        var activeOrders = orders.Where(o => o.Status != "Cancelled").ToList();

        // Build last 6 months chart series
        var chartLabels = new List<string>();
        var chartRevenue = new List<decimal>();
        var chartOrderCounts = new List<int>();

        for (int i = 5; i >= 0; i--)
        {
            var monthDate = DateTime.UtcNow.AddMonths(-i);
            var monthOrders = activeOrders
                .Where(o => o.CreatedAt.Year == monthDate.Year && o.CreatedAt.Month == monthDate.Month)
                .ToList();

            chartLabels.Add(monthDate.ToString("MMM yyyy"));
            chartRevenue.Add(monthOrders.Sum(o => o.TotalAmount));
            chartOrderCounts.Add(monthOrders.Count);
        }

        var vm = new AdminDashboardViewModel
        {
            TotalRevenue = activeOrders.Sum(o => o.TotalAmount),
            TotalOrders = orders.Count,
            TotalProducts = await _db.Products.CountAsync(),
            PendingOrders = orders.Count(o => o.Status == "Pending"),
            TotalCustomers = await _db.Users.CountAsync(u => u.Role == "Customer"),
            RecentOrders = orders.Take(6).ToList(),
            LowStockProducts = await _db.Products
                .Include(p => p.Category)
                .Where(p => p.Stock <= 5)
                .OrderBy(p => p.Stock)
                .ToListAsync(),
            ChartLabels = chartLabels,
            ChartRevenue = chartRevenue,
            ChartOrderCounts = chartOrderCounts
        };

        return View(vm);
    }

    // ==================== PRODUCTS CRUD ====================

    // GET: /Admin/Products
    public async Task<IActionResult> Products(string? search, int? categoryId)
    {
        var query = _db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term));
        }

        if (categoryId.HasValue && categoryId > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Search = search;
        ViewBag.SelectedCategory = categoryId;

        return View(await query.OrderByDescending(p => p.Id).ToListAsync());
    }

    // GET: /Admin/CreateProduct
    public async Task<IActionResult> CreateProduct()
    {
        var vm = new ProductFormViewModel
        {
            Product = new Product(),
            Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync()
        };
        return View("ProductForm", vm);
    }

    // POST: /Admin/CreateProduct
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(ProductFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View("ProductForm", vm);
        }

        if (vm.ImageFile != null)
        {
            var uploadedPath = await SaveImageAsync(vm.ImageFile);
            if (uploadedPath != null) vm.Product.ImageUrl = uploadedPath;
        }
        else if (string.IsNullOrWhiteSpace(vm.Product.ImageUrl))
        {
            vm.Product.ImageUrl = "/images/products/default.svg";
        }

        vm.Product.CreatedAt = DateTime.UtcNow;
        _db.Products.Add(vm.Product);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Product \"{vm.Product.Name}\" created successfully.";
        return RedirectToAction(nameof(Products));
    }

    // GET: /Admin/EditProduct/5
    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        var vm = new ProductFormViewModel
        {
            Product = product,
            Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync()
        };
        return View("ProductForm", vm);
    }

    // POST: /Admin/EditProduct/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(ProductFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
            return View("ProductForm", vm);
        }

        var existing = await _db.Products.FindAsync(vm.Product.Id);
        if (existing == null) return NotFound();

        existing.Name = vm.Product.Name.Trim();
        existing.Description = vm.Product.Description.Trim();
        existing.Price = vm.Product.Price;
        existing.Stock = vm.Product.Stock;
        existing.CategoryId = vm.Product.CategoryId;
        existing.IsFeatured = vm.Product.IsFeatured;

        if (vm.ImageFile != null)
        {
            var uploadedPath = await SaveImageAsync(vm.ImageFile);
            if (uploadedPath != null) existing.ImageUrl = uploadedPath;
        }
        else if (!string.IsNullOrWhiteSpace(vm.Product.ImageUrl))
        {
            existing.ImageUrl = vm.Product.ImageUrl.Trim();
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Product \"{existing.Name}\" updated.";
        return RedirectToAction(nameof(Products));
    }

    // POST: /Admin/DeleteProduct/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        if (await _db.OrderItems.AnyAsync(oi => oi.ProductId == id))
        {
            TempData["Error"] = $"Cannot delete \"{product.Name}\" because it is linked to existing orders. You can set its stock to 0 instead.";
            return RedirectToAction(nameof(Products));
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Product \"{product.Name}\" deleted.";
        return RedirectToAction(nameof(Products));
    }

    // ==================== CATEGORIES CRUD ====================

    // GET: /Admin/Categories
    public async Task<IActionResult> Categories()
    {
        var categories = await _db.Categories
            .Include(c => c.Products)
            .OrderBy(c => c.Name)
            .ToListAsync();
        return View(categories);
    }

    // POST: /Admin/SaveCategory (Create or Update)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCategory(int id, string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Category name is required.";
            return RedirectToAction(nameof(Categories));
        }

        if (id == 0)
        {
            _db.Categories.Add(new Category { Name = name.Trim(), Description = description?.Trim() });
            TempData["Success"] = $"Category \"{name.Trim()}\" added.";
        }
        else
        {
            var category = await _db.Categories.FindAsync(id);
            if (category == null) return NotFound();
            category.Name = name.Trim();
            category.Description = description?.Trim();
            TempData["Success"] = $"Category \"{name.Trim()}\" updated.";
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Categories));
    }

    // POST: /Admin/DeleteCategory/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return NotFound();

        if (category.Products.Any())
        {
            TempData["Error"] = $"Cannot delete \"{category.Name}\" while it still has {category.Products.Count} product(s).";
            return RedirectToAction(nameof(Categories));
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Category \"{category.Name}\" deleted.";
        return RedirectToAction(nameof(Categories));
    }

    // ==================== ORDERS MANAGEMENT ====================

    // GET: /Admin/Orders?status=Pending
    public async Task<IActionResult> Orders(string? status)
    {
        var query = _db.Orders.Include(o => o.Items).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.Status == status);
        }

        ViewBag.SelectedStatus = status;
        ViewBag.Statuses = AllowedOrderStatuses;
        return View(await query.OrderByDescending(o => o.CreatedAt).ToListAsync());
    }

    // GET: /Admin/OrderDetails/5
    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        ViewBag.Statuses = AllowedOrderStatuses;
        return View(order);
    }

    // POST: /Admin/UpdateOrderStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int id, string status)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();

        if (AllowedOrderStatuses.Contains(status))
        {
            order.Status = status;
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Order {order.OrderNumber} status updated to {status}.";
        }

        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    // Helper: save uploaded product image into wwwroot/uploads/products/
    private async Task<string?> SaveImageAsync(IFormFile file)
    {
        var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExts.Contains(ext)) return null;

        var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var filePath = Path.Combine(uploadDir, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/products/{fileName}";
    }
}
