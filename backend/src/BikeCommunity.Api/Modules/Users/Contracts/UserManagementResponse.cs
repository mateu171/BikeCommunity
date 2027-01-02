namespace BikeCommunity.Api.Modules.Users.Contracts;

public sealed record UserManagementResponse(
    string Id,
    string Email,
    string DisplayName,
    bool IsModerator
);
