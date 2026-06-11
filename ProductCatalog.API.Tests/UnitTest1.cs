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
            new Product { Name = "A", Description = "First", Price = 10m, Stock = 1, Discount = 0m },
            new Product { Name = "B", Description = "Second", Price = 20m, Stock = 2, Discount = 5m }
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
            Stock = 5,
            Discount = 10m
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
        var existing = new Product { Name = "Old", Description = "Before", Price = 1m, Stock = 1, Discount = 0m };
        db.Products.Add(existing);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);
        var update = new Product { Name = "New", Description = "After", Price = 2m, Stock = 3, Discount = 25m };

        var result = await controller.Update(existing.Id, update);

        var ok = Assert.IsType<OkObjectResult>(result);
        var updated = Assert.IsType<Product>(ok.Value);
        Assert.Equal("New", updated.Name);
        Assert.Equal("After", updated.Description);
        Assert.Equal(2m, updated.Price);
        Assert.Equal(3, updated.Stock);
        Assert.Equal(25m, updated.Discount);
    }

    [Fact]
    public async Task Delete_WhenExisting_RemovesAndReturnsNoContent()
    {
        await using var db = CreateDbContext();
        var existing = new Product { Name = "DeleteMe", Description = "Soon gone", Price = 5m, Stock = 1, Discount = 0m };
        db.Products.Add(existing);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);

        var result = await controller.Delete(existing.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(await db.Products.ToListAsync());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void IsDiscountValid_ReturnsTrue_ForInclusiveRange(decimal discount)
    {
        var product = new Product { Discount = discount };

        var result = product.IsDiscountValid();

        Assert.True(result);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void IsDiscountValid_ReturnsFalse_ForOutOfRange(decimal discount)
    {
        var product = new Product { Discount = discount };

        var result = product.IsDiscountValid();

        Assert.False(result);
    }

    [Fact]
    public async Task Create_WithInvalidDiscount_ReturnsBadRequest_AndDoesNotPersist()
    {
        await using var db = CreateDbContext();
        var controller = new ProductsController(db);
        var newProduct = new Product
        {
            Name = "Invalid",
            Description = "Invalid discount",
            Price = 10m,
            Stock = 2,
            Discount = -1m
        };

        var result = await controller.Create(newProduct);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Discount must be between 0 and 100.", badRequest.Value);
        Assert.Equal(0, await db.Products.CountAsync());
    }

    [Fact]
    public async Task Create_WithMaximumDiscount_Succeeds()
    {
        await using var db = CreateDbContext();
        var controller = new ProductsController(db);
        var newProduct = new Product
        {
            Name = "MaxDiscount",
            Description = "Boundary",
            Price = 10m,
            Stock = 2,
            Discount = 100m
        };

        var result = await controller.Create(newProduct);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var product = Assert.IsType<Product>(created.Value);
        Assert.Equal(100m, product.Discount);
    }

    [Fact]
    public async Task Update_WithInvalidDiscount_ReturnsBadRequest_AndDoesNotModifyExisting()
    {
        await using var db = CreateDbContext();
        var existing = new Product { Name = "Old", Description = "Before", Price = 1m, Stock = 1, Discount = 10m };
        db.Products.Add(existing);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);
        var update = new Product { Name = "New", Description = "After", Price = 2m, Stock = 3, Discount = 101m };

        var result = await controller.Update(existing.Id, update);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Discount must be between 0 and 100.", badRequest.Value);

        var unchanged = await db.Products.FindAsync(existing.Id);
        Assert.NotNull(unchanged);
        Assert.Equal("Old", unchanged!.Name);
        Assert.Equal(10m, unchanged.Discount);
    }

    [Fact]
    public async Task GetById_ReturnsProductWithDiscount()
    {
        await using var db = CreateDbContext();
        var existing = new Product { Name = "Discounted", Description = "Product", Price = 5m, Stock = 1, Discount = 30m };
        db.Products.Add(existing);
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);

        var result = await controller.GetById(existing.Id);

        var ok = Assert.IsType<OkObjectResult>(result);
        var product = Assert.IsType<Product>(ok.Value);
        Assert.Equal(30m, product.Discount);
    }

    [Fact]
    public async Task GetAll_IncludesDiscountField()
    {
        await using var db = CreateDbContext();
        db.Products.AddRange(
            new Product { Name = "A", Description = "First", Price = 10m, Stock = 1, Discount = 0m },
            new Product { Name = "B", Description = "Second", Price = 20m, Stock = 2, Discount = 9m }
        );
        await db.SaveChangesAsync();

        var controller = new ProductsController(db);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var products = Assert.IsAssignableFrom<IEnumerable<Product>>(ok.Value).ToList();
        Assert.Contains(products, p => p.Discount == 9m);
        Assert.Contains(products, p => p.Discount == 0m);
    }

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"ProductCatalogTests_{Guid.NewGuid()}")
            .Options;

        return new AppDbContext(options);
    }
}
