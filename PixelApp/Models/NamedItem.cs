namespace PixelApp.Models;

public sealed class NamedItem
{
    public required int Id { get; init; }
    public required string Name { get; init; }

    public override string ToString() => Name;
}
