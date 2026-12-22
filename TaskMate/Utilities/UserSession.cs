
namespace TaskMate.Utilities;

internal static class UserSession
{
    public static int? UserId { get; private set; }

    public static string? UserName { get; private set; }

    public static void Login(int userId, string userName)
    {
        UserId = userId;
        UserName = userName;
    }

    public static void Rename(string userName) => UserName = userName;

    public static void Logout()
    {
        UserId = null;
        UserName = null;
    }
}
