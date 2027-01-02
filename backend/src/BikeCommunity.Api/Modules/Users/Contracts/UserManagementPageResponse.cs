namespace BikeCommunity.Api.Modules.Users.Contracts;

public sealed record UserManagementPageResponse(
    IReadOnlyCollection<UserManagementResponse> Users,
    int Page,
    int PageSize,
    int TotalCount
);
