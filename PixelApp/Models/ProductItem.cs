namespace PixelApp.Models;

public sealed class ProductItem
{
    public required int Id { get; init; }
    public required string Articule { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string Description { get; init; }
    public required int ManufacturerId { get; init; }
    public required string Manufacturer { get; init; }
    public required int ExporterId { get; init; }
    public required string Exporter { get; init; }
    public required decimal Price { get; init; }
    public required string Measurement { get; init; }
    public required int Quantity { get; init; }
    public required decimal Discount { get; init; }
    public string? ImageUrl { get; init; }

    public decimal FinalPrice => Math.Round(Price * (1 - Discount / 100m), 2);
    public bool HasDiscount => Discount > 0;
    public bool HighDiscount => Discount > 20;
    public bool OutOfStock => Quantity == 0;
}
