using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.API.Controllers;
using ProductCatalog.API.Data;
using ProductCatalog.API.Models;

namespace ProductCatalog.API.Tests;

public class ProductsControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithAllProducts()
    {
        await using var db = CreateDbContext();
        db.Products.AddRange(
            new Product { Name = "A", Description = "First", Price = 10m, Stock = 1 },
            new Product { Name = "B", Description = "Second", Price = 20m, Stock = 2 }
        );
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsAssignableFrom<IEnumerable<Product>>(ok.Value);
        Assert.Equal(2, products.Count());
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFound()
    {
        await using var db = CreateDbContext();
        var controller = new ProductsController(db);

        var result = await controller.GetById(999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_AssignsId_AndReturnsCreatedAtAction()
    {
        await using var db = CreateDbContext();
        var controller = new ProductsController(db);
        var newProduct = new Product
        {
            Id = 99,
            Name = "Keyboard",
            Description = "Mechanical",
            Price = 89.99m,
            Stock = 5
        };

        var result = await controller.Create(newProduct);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var product = Assert.IsType<Product>(created.Value);
        Assert.Equal(nameof(ProductsController.GetById), created.ActionName);
        Assert.NotEqual(99, product.Id);
        Assert.Equal(1, await db.Products.CountAsync());
    }

    [Fact]
    public async Task Update_WhenExisting_UpdatesAndReturnsOk()
    {
        await using var db = CreateDbContext();
        var existing = new Product { Name = "Old", Description = "Before", Price = 1m, Stock = 1 };
        db.Products.Add(existing);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);
        var update = new Product { Name = "New", Description = "After", Price = 2m, Stock = 3 };

        var result = await controller.Update(existing.Id, update);

        var ok = Assert.IsType<OkObjectResult>(result);
        var updated = Assert.IsType<Product>(ok.Value);
        Assert.Equal("New", updated.Name);
        Assert.Equal("After", updated.Description);
        Assert.Equal(2m, updated.Price);
        Assert.Equal(3, updated.Stock);
    }

    [Fact]
    public async Task Delete_WhenExisting_RemovesAndReturnsNoContent()
    {
        await using var db = CreateDbContext();
        var existing = new Product { Name = "DeleteMe", Description = "Soon gone", Price = 5m, Stock = 1 };
        db.Products.Add(existing);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);

        var result = await controller.Delete(existing.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(await db.Products.ToListAsync());
    }

    // Discount Validation Tests
    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    [InlineData(50.5)]
    public void IsDiscountValid_WithValidValues_ReturnsTrue(decimal discount)
    {
        var product = new Product { Discount = discount };

        Assert.True(product.IsDiscountValid());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    [InlineData(101)]
    [InlineData(1000)]
    public void IsDiscountValid_WithInvalidValues_ReturnsFalse(decimal discount)
    {
        var product = new Product { Discount = discount };

        Assert.False(product.IsDiscountValid());
    }

    [Fact]
    public async Task Create_WithValidDiscount_ReturnsCreatedWithDiscount()
    {
        await using var db = CreateDbContext();
        var controller = new ProductsController(db);
        var newProduct = new Product
        {
            Name = "Discounted Item",
            Description = "On sale",
            Price = 100m,
            Stock = 10,
            Discount = 15
        };

        var result = await controller.Create(newProduct);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var product = Assert.IsType<Product>(created.Value);
        Assert.Equal(15m, product.Discount);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(101)]
    [InlineData(150)]
    public async Task Create_WithInvalidDiscount_ReturnsBadRequest(decimal invalidDiscount)
    {
        await using var db = CreateDbContext();
        var controller = new ProductsController(db);
        var newProduct = new Product
        {
            Name = "Invalid Item",
            Description = "Bad discount",
            Price = 100m,
            Stock = 10,
            Discount = invalidDiscount
        };

        var result = await controller.Create(newProduct);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Discount must be between 0 and 100.", badRequest.Value);
        Assert.Empty(await db.Products.ToListAsync());
    }

    [Fact]
    public async Task Update_WithValidDiscount_ReturnsOkWithDiscount()
    {
        await using var db = CreateDbContext();
        var existing = new Product { Name = "Item", Description = "Desc", Price = 100m, Stock = 5, Discount = 0 };
        db.Products.Add(existing);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);
        var update = new Product { Name = "Item", Description = "Desc", Price = 100m, Stock = 5, Discount = 25 };

        var result = await controller.Update(existing.Id, update);

        var ok = Assert.IsType<OkObjectResult>(result);
        var updated = Assert.IsType<Product>(ok.Value);
        Assert.Equal(25m, updated.Discount);
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(101)]
    public async Task Update_WithInvalidDiscount_ReturnsBadRequest(decimal invalidDiscount)
    {
        await using var db = CreateDbContext();
        var existing = new Product { Name = "Item", Description = "Desc", Price = 100m, Stock = 5, Discount = 0 };
        db.Products.Add(existing);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);
        var update = new Product { Name = "Item", Description = "Desc", Price = 100m, Stock = 5, Discount = invalidDiscount };

        var result = await controller.Update(existing.Id, update);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Discount must be between 0 and 100.", badRequest.Value);
        
        // Verify the product in database was not updated
        var product = await db.Products.FindAsync(existing.Id);
        Assert.Equal(0m, product!.Discount);
    }

    [Fact]
    public async Task GetAll_ReturnsProductsWithDiscountField()
    {
        await using var db = CreateDbContext();
        db.Products.AddRange(
            new Product { Name = "Item1", Description = "Desc1", Price = 100m, Stock = 5, Discount = 10 },
            new Product { Name = "Item2", Description = "Desc2", Price = 200m, Stock = 3, Discount = 0 }
        );
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsAssignableFrom<IEnumerable<Product>>(ok.Value).ToList();
        Assert.All(products, p => Assert.InRange(p.Discount, 0, 100));
    }

    [Fact]
    public async Task GetById_ReturnsProductWithDiscountField()
    {
        await using var db = CreateDbContext();
        var product = new Product { Name = "Item", Description = "Desc", Price = 100m, Stock = 5, Discount = 20 };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);

        var result = await controller.GetById(product.Id);

        var ok = Assert.IsType<OkObjectResult>(result);
        var retrieved = Assert.IsType<Product>(ok.Value);
        Assert.Equal(20m, retrieved.Discount);
    }

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"ProductCatalogTests_{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }
}
