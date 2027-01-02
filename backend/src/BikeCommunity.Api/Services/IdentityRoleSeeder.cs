using BikeCommunity.Api.Constants;
using BikeCommunity.Api.Modules.Users.Domain;
using BikeCommunity.Api.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BikeCommunity.Api.Services;

public class IdentityRoleSeeder
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AdminBootstrapOptions _adminOptions;

    public IdentityRoleSeeder(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IOptions<AdminBootstrapOptions> adminOptions)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _adminOptions = adminOptions.Value;
    }

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await AssignUserRoleToExistingUsersAsync();

        if (_adminOptions.Enabled)
        {
            await SeedAdminAsync();
        }
    }

    private async Task SeedRolesAsync()
    {
        foreach (var role in ApplicationRoles.All)
        {
            if (await _roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await _roleManager.CreateAsync(
                new IdentityRole(role)
            );

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description)
                );

                throw new InvalidOperationException(
                    $"Failed to create role '{role}': {errors}"
                );
            }
        }
    }

    private async Task AssignUserRoleToExistingUsersAsync()
    {
        var users = await _userManager.Users
            .Where(user => !user.IsDeleted)
            .ToListAsync();

        foreach (var user in users)
        {
            if (await _userManager.IsInRoleAsync(
                user,
                ApplicationRoles.User))
            {
                continue;
            }

            var result = await _userManager.AddToRoleAsync(
                user,
                ApplicationRoles.User
            );

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description)
                );

                throw new InvalidOperationException(
                    $"Failed to assign User role to user '{user.Id}': {errors}"
                );
            }
        }
    }

    private async Task SeedAdminAsync()
    {
        if (string.IsNullOrWhiteSpace(_adminOptions.Email) ||
            string.IsNullOrWhiteSpace(_adminOptions.Password) ||
            string.IsNullOrWhiteSpace(_adminOptions.DisplayName))
        {
            throw new InvalidOperationException(
                "Admin bootstrap is enabled, but its configuration is incomplete."
            );
        }

        var email = _adminOptions.Email.Trim();

        if (_adminOptions.DisplayName.Trim().Length > 50)
        {
            throw new InvalidOperationException(
                "Admin display name cannot exceed 50 characters."
            );
        }

        var admin = await _userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Email = email,
                UserName = email,
                DisplayName = _adminOptions.DisplayName.Trim(),
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(
                admin,
                _adminOptions.Password
            );

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    createResult.Errors.Select(error => error.Description)
                );

                throw new InvalidOperationException(
                    $"Failed to create initial administrator: {errors}"
                );
            }
        }
        else if (admin.IsDeleted)
        {
            throw new InvalidOperationException(
                "The configured administrator account is soft-deleted."
            );
        }

        await EnsureRoleAsync(admin, ApplicationRoles.User);
        await EnsureRoleAsync(admin, ApplicationRoles.Admin);
    }

    private async Task EnsureRoleAsync(
        ApplicationUser user,
        string role)
    {
        if (await _userManager.IsInRoleAsync(user, role))
        {
            return;
        }

        var result = await _userManager.AddToRoleAsync(user, role);

        if (!result.Succeeded)
        {
            var errors = string.Join(
                "; ",
                result.Errors.Select(error => error.Description)
            );

            throw new InvalidOperationException(
                $"Failed to assign role '{role}' to user '{user.Id}': {errors}"
            );
        }
    }
}
