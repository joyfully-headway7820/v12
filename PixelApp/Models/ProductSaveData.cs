namespace PixelApp.Models;

public sealed class ProductSaveData
{
    public required string Articule { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string Description { get; init; }
    public required int ManufacturerId { get; init; }
    public required int ExporterId { get; init; }
    public required decimal Price { get; init; }
    public required string Measurement { get; init; }
    public required int Quantity { get; init; }
    public required decimal Discount { get; init; }
    public string? ImageUrl { get; init; }
}
