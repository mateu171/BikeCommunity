using System.Security.Claims;
using BikeCommunity.Api.Constants;
using BikeCommunity.Api.Modules.Users.Application.Services;
using BikeCommunity.Api.Modules.Users.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BikeCommunity.Api.Controllers;

[ApiController]
[Route(UserManagementConstants.Route)]
[Authorize(Policy = AuthorizationPolicies.Admin)]
public class UsersController : ControllerBase
{
    private readonly UserRoleService _userRoleService;

    public UsersController(UserRoleService userRoleService)
    {
        _userRoleService = userRoleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers(
        [FromQuery] int page = UserManagementConstants.DefaultPage,
        [FromQuery] int pageSize = UserManagementConstants.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        if (page < UserManagementConstants.DefaultPage ||
            pageSize is < UserManagementConstants.MinPageSize or
                > UserManagementConstants.MaxPageSize)
        {
            return BadRequest(new
            {
                message = UserManagementMessages.InvalidPagination
            });
        }

        var result = await _userRoleService.GetUsersAsync(
            page,
            pageSize,
            cancellationToken
        );

        return Ok(result);
    }

    [HttpPut(UserManagementConstants.ModeratorRoute)]
    public async Task<IActionResult> AssignModerator(
        string userId,
        CancellationToken cancellationToken)
    {
        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorId))
            return Unauthorized();

        var result = await _userRoleService.AssignModeratorAsync(
            userId,
            actorId,
            cancellationToken
        );

        return MapResult(result);
    }

    [HttpDelete(UserManagementConstants.ModeratorRoute)]
    public async Task<IActionResult> RemoveModerator(
        string userId,
        CancellationToken cancellationToken)
    {
        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(actorId))
            return Unauthorized();

        var result = await _userRoleService.RemoveModeratorAsync(
            userId,
            actorId,
            cancellationToken
        );

        return MapResult(result);
    }

    private IActionResult MapResult(UserRoleOperationResult result)
    {
        return result switch
        {
            UserRoleOperationResult.Success =>
                NoContent(),

            UserRoleOperationResult.UserNotFound =>
                NotFound(new
                {
                    message = UserManagementMessages.UserNotFound
                }),

            UserRoleOperationResult.UserDeleted =>
                BadRequest(new
                {
                    message = UserManagementMessages.UserDeleted
                }),

            UserRoleOperationResult.AlreadyModerator =>
                Conflict(new
                {
                    message = UserManagementMessages.AlreadyModerator
                }),

            UserRoleOperationResult.NotModerator =>
                Conflict(new
                {
                    message = UserManagementMessages.NotModerator
                }),

            _ =>
                StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = UserManagementMessages.RoleChangeFailed
                    }
                )
        };
    }
}
