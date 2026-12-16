namespace PixelApp.Models;

public sealed class OrderItem
{
    public required int Id { get; init; }
    public required string Articule { get; init; }
    public required string Status { get; init; }
    public required int GivePointId { get; init; }
    public required string GivePointAddress { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime GiveDate { get; init; }
}
