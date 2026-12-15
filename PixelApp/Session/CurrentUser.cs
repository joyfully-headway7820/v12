using PixelApp.Models;

namespace PixelApp.Session;

public static class CurrentUser
{
    public static AppUser? Value { get; private set; }

    public static void SignIn(AppUser user) => Value = user;

    public static void SignOut() => Value = null;

    public static void EnterAsGuest() =>
        Value = new AppUser
        {
            FullName = "Гость",
            Role = "Гость",
            Login = string.Empty
        };
}
