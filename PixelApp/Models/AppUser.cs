namespace PixelApp.Models;

public sealed class AppUser
{
    public required string FullName { get; init; }
    public required string Role { get; init; }
    public required string Login { get; init; }

    public bool IsGuest => Role == "Гость";
    public bool IsManager => Role is "Менеджер" or "Администратор";
    public bool IsAdmin => Role == "Администратор";
}
