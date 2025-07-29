public static class UserSession
{
    public static int CurrentUserId { get; private set; }
    public static string? CurrentUserName { get; private set; }
    public static bool IsLoggedIn { get; private set; }

    public static void Login(int userId, string userName)
    {
        CurrentUserId = userId;
        CurrentUserName = userName;
        IsLoggedIn = true;
    }

    public static void Logout()
    {
        CurrentUserId = 0;
        CurrentUserName = null;
        IsLoggedIn = false;
    }
}