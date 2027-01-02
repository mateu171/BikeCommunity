namespace BikeCommunity.Api.Modules.Users.Constants;

public static class UserManagementConstants
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MinPageSize = 1;
    public const int MaxPageSize = 100;

    public const string Route = "api/users";
    public const string ModeratorRoute = "{userId}/moderator";
}
