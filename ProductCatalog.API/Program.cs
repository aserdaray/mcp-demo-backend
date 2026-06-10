using Microsoft.EntityFrameworkCore;
using ProductCatalog.API.Data;
using ProductCatalog.API.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("ProductCatalog"));

builder.Services.AddControllers();

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

// Seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Products.AddRange(
        new Product { Name = "Laptop Pro 15", Description = "High-performance laptop with 15\" display", Price = 1299.99m, Stock = 42, Discount = 10 },
        new Product { Name = "Wireless Mouse", Description = "Ergonomic wireless mouse with 1-year battery life", Price = 29.99m, Stock = 150, Discount = 5 },
        new Product { Name = "Mechanical Keyboard", Description = "TKL mechanical keyboard with Cherry MX switches", Price = 89.99m, Stock = 75, Discount = 0 },
        new Product { Name = "4K Monitor", Description = "27\" 4K IPS monitor with USB-C connectivity", Price = 499.99m, Stock = 30, Discount = 15 },
        new Product { Name = "USB-C Hub", Description = "7-in-1 USB-C hub with HDMI and ethernet", Price = 49.99m, Stock = 200, Discount = 20 },
        new Product { Name = "Noise Cancelling Headphones", Description = "Over-ear ANC headphones with 30h battery", Price = 249.99m, Stock = 60, Discount = 12 },
        new Product { Name = "Webcam HD", Description = "1080p webcam with built-in microphone", Price = 69.99m, Stock = 90, Discount = 8 },
        new Product { Name = "SSD 1TB", Description = "NVMe M.2 SSD, read speed up to 3500 MB/s", Price = 119.99m, Stock = 110, Discount = 0 }
    );
    db.SaveChanges();
}

app.UseCors();
app.MapControllers();
app.Run();
