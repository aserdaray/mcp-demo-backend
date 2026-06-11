namespace ProductCatalog.API.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public decimal Discount { get; set; } = 0m;

    public bool IsDiscountValid()
    {
        return Discount >= 0m && Discount <= 100m;
    }
}
