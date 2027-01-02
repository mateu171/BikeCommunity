using BikeCommunity.Api.Constants;
using BikeCommunity.Api.Data;
using BikeCommunity.Api.Modules.Audit.Domain;
using BikeCommunity.Api.Modules.Users.Contracts;
using BikeCommunity.Api.Modules.Users.Domain;
using BikeCommunity.Api.Modules.Users.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BikeCommunity.Api.Modules.Users.Application.Services;

public enum UserRoleOperationResult
{
    Success,
    UserNotFound,
    UserDeleted,
    AlreadyModerator,
    NotModerator,
    Failed
}

public class UserRoleService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _dbContext;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<UserRoleService> _logger;

    public UserRoleService(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext,
        TimeProvider timeProvider,
        ILogger<UserRoleService> logger)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<UserManagementPageResponse> GetUsersAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _userManager.Users
            .AsNoTracking()
            .Where(user => !user.IsDeleted)
            .OrderBy(user => user.DisplayName)
            .ThenBy(user => user.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var offset = ((long)page - 1) * pageSize;

        var users = offset > int.MaxValue
            ? []
            : await query
                .Skip((int)offset)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

        var moderatorIds = new HashSet<string>();

        if (users.Count > 0)
        {
            var userIds = users
                .Select(user => user.Id)
                .ToArray();

            var moderatorRoleId = await _dbContext.Roles
                .AsNoTracking()
                .Where(role =>
                    role.NormalizedName ==
                    ApplicationRoles.Moderator.ToUpperInvariant())
                .Select(role => role.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (moderatorRoleId is not null)
            {
                moderatorIds = await _dbContext.UserRoles
                    .AsNoTracking()
                    .Where(userRole =>
                        userRole.RoleId == moderatorRoleId &&
                        userIds.Contains(userRole.UserId))
                    .Select(userRole => userRole.UserId)
                    .ToHashSetAsync(cancellationToken);
            }
        }

        var response = users.Select(user =>
            new UserManagementResponse(
                user.Id,
                user.Email ?? string.Empty,
                user.DisplayName,
                moderatorIds.Contains(user.Id)
            )
        ).ToArray();

        return new UserManagementPageResponse(
            response,
            page,
            pageSize,
            totalCount
        );
    }

    public async Task<UserRoleOperationResult> AssignModeratorAsync(
        string userId,
        string actorId,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return UserRoleOperationResult.UserNotFound;

            if (user.IsDeleted)
                return UserRoleOperationResult.UserDeleted;

            if (await _userManager.IsInRoleAsync(
                user,
                ApplicationRoles.Moderator))
            {
                return UserRoleOperationResult.AlreadyModerator;
            }

            if (!await EnsureUserRoleAsync(user))
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return UserRoleOperationResult.Failed;
            }

            var result = await _userManager.AddToRoleAsync(
                user,
                ApplicationRoles.Moderator
            );

            if (!result.Succeeded)
            {
                LogIdentityFailure(userId, "assign Moderator", result);
                await transaction.RollbackAsync(CancellationToken.None);
                return UserRoleOperationResult.Failed;
            }

            AddAuditLog(
                actorId,
                UserManagementAuditConstants.ModeratorAssigned,
                user.Id
            );

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return UserRoleOperationResult.Success;
        }
        catch (Exception exception) when (
            exception is not OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);

            _logger.LogError(
                exception,
                "Failed to assign Moderator role to user {UserId}.",
                userId
            );

            return UserRoleOperationResult.Failed;
        }
    }

    public async Task<UserRoleOperationResult> RemoveModeratorAsync(
        string userId,
        string actorId,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return UserRoleOperationResult.UserNotFound;

            if (user.IsDeleted)
                return UserRoleOperationResult.UserDeleted;

            if (!await _userManager.IsInRoleAsync(
                user,
                ApplicationRoles.Moderator))
            {
                return UserRoleOperationResult.NotModerator;
            }

            if (!await EnsureUserRoleAsync(user))
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return UserRoleOperationResult.Failed;
            }

            var result = await _userManager.RemoveFromRoleAsync(
                user,
                ApplicationRoles.Moderator
            );

            if (!result.Succeeded)
            {
                LogIdentityFailure(userId, "remove Moderator", result);
                await transaction.RollbackAsync(CancellationToken.None);
                return UserRoleOperationResult.Failed;
            }

            AddAuditLog(
                actorId,
                UserManagementAuditConstants.ModeratorRemoved,
                user.Id
            );

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return UserRoleOperationResult.Success;
        }
        catch (Exception exception) when (
            exception is not OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);

            _logger.LogError(
                exception,
                "Failed to remove Moderator role from user {UserId}.",
                userId
            );

            return UserRoleOperationResult.Failed;
        }
    }

    private async Task<bool> EnsureUserRoleAsync(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, ApplicationRoles.User))
            return true;

        var result = await _userManager.AddToRoleAsync(
            user,
            ApplicationRoles.User
        );

        if (result.Succeeded)
            return true;

        LogIdentityFailure(user.Id, "ensure User role", result);
        return false;
    }

    private void AddAuditLog(
        string actorId,
        string action,
        string targetUserId)
    {
        _dbContext.AuditLogs.Add(new AuditLog
        {
            UserId = actorId,
            Action = action,
            EntityType = UserManagementAuditConstants.EntityType,
            EntityId = targetUserId,
            Details = UserManagementAuditConstants.ModeratorRoleDetails,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime
        });
    }

    private void LogIdentityFailure(
        string userId,
        string operation,
        IdentityResult result)
    {
        _logger.LogError(
            "Failed to {Operation} for user {UserId}: {Errors}",
            operation,
            userId,
            string.Join(
                "; ",
                result.Errors.Select(error => error.Code)
            )
        );
    }
}
