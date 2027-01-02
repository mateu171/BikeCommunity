namespace BikeCommunity.Api.Modules.Users.Constants;

public static class UserManagementMessages
{
    public const string InvalidPagination =
        "Page must be greater than zero and pageSize must be between 1 and 100.";

    public const string UserNotFound =
        "Користувача не знайдено.";

    public const string UserDeleted =
        "Не можна змінювати роль видаленого користувача.";

    public const string AlreadyModerator =
        "Користувач уже є модератором.";

    public const string NotModerator =
        "Користувач не має ролі модератора.";

    public const string RoleChangeFailed =
        "Не вдалося змінити роль користувача.";
}
