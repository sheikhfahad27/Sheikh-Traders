using Microsoft.AspNetCore.Identity;
using SimpleShop.Models;

namespace SimpleShop.Data;

/// <summary>
/// Seeds sample categories, products, users, and orders on first launch.
/// </summary>
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        // Create database and tables automatically if they don't exist
        db.Database.EnsureCreated();

        // Only seed if database is empty
        if (db.Users.Any()) return;

        var hasher = new PasswordHasher<User>();

        // 1. Seed Admin and Demo Customer
        var admin = new User
        {
            FullName = "Store Admin",
            Email = "admin@simpleshop.com",
            Role = "Admin"
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

        var customer = new User
        {
            FullName = "Ali Raza",
            Email = "customer@simpleshop.com",
            Role = "Customer"
        };
        customer.PasswordHash = hasher.HashPassword(customer, "User@123");

        db.Users.AddRange(admin, customer);
        db.SaveChanges();

        // 2. Seed Categories
        var electronics = new Category { Name = "Electronics", Description = "Smart gadgets, audio gear, and everyday tech" };
        var fashion = new Category { Name = "Fashion", Description = "Minimalist apparel and everyday wear" };
        var home = new Category { Name = "Home & Living", Description = "Modern desk lamps, mugs, and decor" };
        var accessories = new Category { Name = "Accessories", Description = "Bags, watches, and daily carry essentials" };

        db.Categories.AddRange(electronics, fashion, home, accessories);
        db.SaveChanges();

        // 3. Seed Products
        var products = new List<Product>
        {
            new()
            {
                Name = "Studio Wireless Headphones",
                Description = "Active noise-cancelling over-ear headphones with 40-hour battery life and rich studio sound.",
                Price = 149.99m,
                Stock = 24,
                ImageUrl = "/images/products/headphones.svg",
                IsFeatured = true,
                CategoryId = electronics.Id
            },
            new()
            {
                Name = "Pro Smart Watch S4",
                Description = "AMOLED fitness & notification smartwatch with heart-rate tracking and 7-day battery.",
                Price = 199.00m,
                Stock = 15,
                ImageUrl = "/images/products/smartwatch.svg",
                IsFeatured = true,
                CategoryId = electronics.Id
            },
            new()
            {
                Name = "Mechanical Tactile Keyboard",
                Description = "Compact 75% wireless mechanical keyboard with hot-swappable switches and warm backlight.",
                Price = 119.50m,
                Stock = 4, // Low stock to demonstrate Admin low-stock alert
                ImageUrl = "/images/products/keyboard.svg",
                IsFeatured = true,
                CategoryId = electronics.Id
            },
            new()
            {
                Name = "Classic Leather Backpack",
                Description = "Water-resistant urban commuter backpack with padded 16-inch laptop sleeve.",
                Price = 89.00m,
                Stock = 18,
                ImageUrl = "/images/products/backpack.svg",
                IsFeatured = true,
                CategoryId = accessories.Id
            },
            new()
            {
                Name = "Minimalist Cotton Hoodie",
                Description = "Heavyweight 400gsm combed cotton hoodie tailored for everyday comfort.",
                Price = 59.00m,
                Stock = 35,
                ImageUrl = "/images/products/hoodie.svg",
                IsFeatured = false,
                CategoryId = fashion.Id
            },
            new()
            {
                Name = "Aero Running Sneakers",
                Description = "Breathable knit upper with cushioned foam midsole for all-day walking or running.",
                Price = 109.00m,
                Stock = 3, // Low stock
                ImageUrl = "/images/products/sneakers.svg",
                IsFeatured = false,
                CategoryId = fashion.Id
            },
            new()
            {
                Name = "Nordic Desk Lamp",
                Description = "Matte aluminum LED desk lamp with stepless dimming and warm-to-cool color control.",
                Price = 64.99m,
                Stock = 20,
                ImageUrl = "/images/products/lamp.svg",
                IsFeatured = false,
                CategoryId = home.Id
            },
            new()
            {
                Name = "Ceramic Pour-Over Mug Set",
                Description = "Hand-glazed matte ceramic coffee mug and matching coaster, dishwasher safe.",
                Price = 34.00m,
                Stock = 42,
                ImageUrl = "/images/products/mug.svg",
                IsFeatured = false,
                CategoryId = home.Id
            }
        };

        db.Products.AddRange(products);
        db.SaveChanges();

        // 4. Seed Sample Orders (so the Admin Dashboard charts and tables look complete right away)
        var now = DateTime.UtcNow;
        var sampleOrders = new List<Order>
        {
            new()
            {
                OrderNumber = "ORD-1001",
                UserId = customer.Id,
                CustomerName = "Ali Raza",
                CustomerEmail = "customer@simpleshop.com",
                Phone = "+92 300 1234567",
                ShippingAddress = "House 14, Block C, Gulberg III",
                City = "Lahore",
                Status = "Delivered",
                CreatedAt = now.AddMonths(-2),
                TotalAmount = 238.99m,
                Items = new List<OrderItem>
                {
                    new() { ProductId = products[0].Id, ProductName = products[0].Name, UnitPrice = products[0].Price, Quantity = 1 },
                    new() { ProductId = products[3].Id, ProductName = products[3].Name, UnitPrice = products[3].Price, Quantity = 1 }
                }
            },
            new()
            {
                OrderNumber = "ORD-1002",
                CustomerName = "Sara Khan",
                CustomerEmail = "sara@example.com",
                Phone = "+92 321 9876543",
                ShippingAddress = "Flat 402, Clifton View",
                City = "Karachi",
                Status = "Delivered",
                CreatedAt = now.AddMonths(-1),
                TotalAmount = 199.00m,
                Items = new List<OrderItem>
                {
                    new() { ProductId = products[1].Id, ProductName = products[1].Name, UnitPrice = products[1].Price, Quantity = 1 }
                }
            },
            new()
            {
                OrderNumber = "ORD-1003",
                CustomerName = "Bilal Ahmed",
                CustomerEmail = "bilal@example.com",
                Phone = "+92 333 5554433",
                ShippingAddress = "Street 9, F-10/2",
                City = "Islamabad",
                Status = "Shipped",
                CreatedAt = now.AddDays(-5),
                TotalAmount = 184.49m,
                Items = new List<OrderItem>
                {
                    new() { ProductId = products[2].Id, ProductName = products[2].Name, UnitPrice = products[2].Price, Quantity = 1 },
                    new() { ProductId = products[6].Id, ProductName = products[6].Name, UnitPrice = products[6].Price, Quantity = 1 }
                }
            },
            new()
            {
                OrderNumber = "ORD-1004",
                UserId = customer.Id,
                CustomerName = "Ali Raza",
                CustomerEmail = "customer@simpleshop.com",
                Phone = "+92 300 1234567",
                ShippingAddress = "House 14, Block C, Gulberg III",
                City = "Lahore",
                Status = "Pending",
                CreatedAt = now.AddDays(-1),
                TotalAmount = 118.00m,
                Items = new List<OrderItem>
                {
                    new() { ProductId = products[4].Id, ProductName = products[4].Name, UnitPrice = products[4].Price, Quantity = 2 }
                }
            }
        };

        db.Orders.AddRange(sampleOrders);
        db.SaveChanges();
    }
}
