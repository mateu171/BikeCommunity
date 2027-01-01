namespace BikeCommunity.Api.Constants;

public static class ApplicationRoles
{
    public const string User = "User";
    public const string Moderator = "Moderator";
    public const string Admin = "Admin";

    public static readonly string[] All =
    [
        User,
        Moderator,
        Admin
    ];
}
