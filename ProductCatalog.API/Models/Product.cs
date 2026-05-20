namespace ProductCatalog.API.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public decimal Discount { get; set; } = 0;

    /// <summary>
    /// Validates that the discount is within acceptable range (0-100).
    /// </summary>
    /// <returns>True if discount is valid; otherwise false.</returns>
    public bool IsDiscountValid() => Discount >= 0 && Discount <= 100;
}
